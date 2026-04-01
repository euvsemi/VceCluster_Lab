using System.Diagnostics;
using System.IO.Ports;

public abstract class SerialDeviceBase : IDisposable
{
    #region Fileds

    private static readonly byte[] EmptyByteArray = Array.Empty<byte>();

    // ReSharper disable once IdentifierTypo
    private readonly object _transmitlocker = new();

    private readonly object _openPortLocker = new();

    #region Reset These Variables Before Transmition

    private readonly AutoResetEvent _waitReplyEvent;
    private readonly Stopwatch _stopWatch;
    private int _waitReplyTimeoutMilliseconds;
    private DateTime? _lastSendTime;
    private string _errorContent;
    private byte[] _receivedData;
    private byte[] _requestBytes;

    #endregion

    private readonly SerialPort _port;

    #endregion

    #region Properties

    public string PortName { get; }
    public int BaudRate { get; }
    public Parity Parity { get; }
    public StopBits StopBits { get; }
    public int DataBits { get; }
    public int SingleSerialFrameTransmissionMilliseconds => (int)Math.Ceiling(9600d / BaudRate * 2);
    public int IntervalBetweenSendingRequest { get; set; }

    #endregion

    // 单链接，长链接
    protected SerialDeviceBase(string portName, int baudRate, Parity parity, StopBits stopBits, int dataBits = 8)
    {
        PortName = portName;
        BaudRate = baudRate;
        Parity = parity;
        StopBits = stopBits;
        DataBits = dataBits;
        _port = new SerialPort();
        _port.PortName = portName;
        _port.BaudRate = baudRate;
        _port.DataBits = dataBits;
        _port.Parity = parity;
        _port.StopBits = stopBits;
        _port.Handshake = Handshake.None;
        _port.RtsEnable = false;
        _port.DtrEnable = false;
        _port.DataReceived += _port_DataReceived;
        _errorContent = string.Empty;
        _receivedData = EmptyByteArray;
        _receivedData = EmptyByteArray;
        _requestBytes = EmptyByteArray;
        _lastSendTime = null;
        _stopWatch = new Stopwatch();
        _waitReplyEvent = new AutoResetEvent(false);
    }

    protected abstract bool IsExpectedReply(byte[] bytesHasRead, byte[] requestBytes, int bytesLengthToRead, int loopTimes);

    protected (byte[] reply, string errorContent) Send(byte[] bytes, int waitCompleteReplyTimeoutMilliseconds = 500)
    {
        try
        {
            Open();
            lock (_transmitlocker)
            {
                if (_lastSendTime != null)
                {
                    if (IntervalBetweenSendingRequest > 0)
                    {
                        double interval = (DateTime.Now - _lastSendTime.Value).TotalMilliseconds;
                        if (interval < IntervalBetweenSendingRequest)
                        {
                            Thread.Sleep((int)Math.Ceiling(IntervalBetweenSendingRequest - interval));
                        }
                    }
                }

                _errorContent = string.Empty;
                _receivedData = EmptyByteArray;
                _waitReplyTimeoutMilliseconds = waitCompleteReplyTimeoutMilliseconds;
                _waitReplyEvent.Reset();
                _requestBytes = bytes.ToArray();
                _port.Write(bytes, 0, bytes.Length);
                _lastSendTime = DateTime.Now;
                _stopWatch.Restart();
                bool timeout = !_waitReplyEvent.WaitOne(_waitReplyTimeoutMilliseconds);
                byte[] returnReceivedData;
                string returnErrorContent;
                if (timeout == false)
                {
                    returnErrorContent = _errorContent;
                    returnReceivedData = _receivedData.ToArray();
                }
                else if (timeout && _receivedData.Length <= 0)
                {
                    returnErrorContent = "Timed out because no reply data was received";
                    returnReceivedData = EmptyByteArray;
                }
                else
                {
                    _waitReplyEvent.WaitOne(_waitReplyTimeoutMilliseconds);
                    returnErrorContent = _errorContent;
                    returnReceivedData = _receivedData.ToArray();
                }
                return (returnReceivedData, returnErrorContent);
            }
        }
        catch (Exception e)
        {
            return (_receivedData.ToArray(), e.ToString());
        }
    }

    private void _port_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        // 必须保证此方法在有限的时间内能返回，也就是必须要有超时机制，否则Close不掉串口。

        var port = (SerialPort)sender;
        try
        {
            // 这个判断很有必要， 因为可能多个线程池线程在同时执行DataReceived事件， 但是只有1个线程拿到锁，其他的线程在排队。 拿到锁的线程把Buffer中的数据读取完毕结束后， 唤醒1个等待线程，等待线程第1步先判断有无可读数据，无直接返回， 这样效率比较高。
            if (port.BytesToRead > 0)
            {
                var buff = new List<byte>();
                int i = 0;
                bool expected;
                do
                {
                    var temp = new byte[port.BytesToRead];
                    // 注意Read不能死等 不要在其他线程轻易调用DiscardIn/OutBuff,会造成Read死等
                    int count = port.Read(temp, 0, temp.Length);
                    // Read阻塞型API. 直到缓冲区至少有1个字节可读便返回，如果长时间缓冲区为0，则一直阻塞，直到超时抛出TimeoutException,如果Timeout值是-1，则一直阻塞。 temp.Length - offset 如果是0，表示不读取，任何情况下Read都会立刻返回，不存在阻塞情况。
                    if (count > 0)
                    {
                        buff.AddRange(temp.Take(count));
                        _receivedData = buff.ToArray();
                    }

                    expected = IsExpectedReply(buff.ToArray(), _requestBytes.ToArray(), port.BytesToRead, i++);
                    if (expected)
                    {
                        break;
                    }

                    if (_waitReplyTimeoutMilliseconds > 0 && _stopWatch.ElapsedMilliseconds > _waitReplyTimeoutMilliseconds)
                    {
                        _errorContent = "Timeout! Although some data has been received, it cannot be resolved into a completed and valid reply frame.";
                        break;
                    }
                } while (expected == false);
            }
        }
        catch (Exception exception)
        {
            _errorContent = exception.ToString();
        }
        finally
        {
            _stopWatch.Stop();
            _waitReplyEvent.Set();
        }
    }

    private void Open()
    {
        // ReSharper disable once InconsistentlySynchronizedField
        if (!_port.IsOpen)
        {
            lock (_openPortLocker)
            {
                if (!_port.IsOpen)
                {
                    _port.Open();
                }
            }
        }
    }

    #region Disposable

    private void ReleaseUnmanagedResources()
    {
        // TODO release unmanaged resources here
    }

    protected virtual void Dispose(bool disposing)
    {
        ReleaseUnmanagedResources();
        if (disposing)
        {
            _port.DataReceived -= _port_DataReceived;
            _waitReplyEvent.Dispose();
            _port.Dispose();
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~SerialDeviceBase()
    {
        Dispose(false);
    }

    #endregion
}