// See https://aka.ms/new-console-template for more information

using System.IO.Ports;

SerialPort sp = new SerialPort("COM2");
sp.DataBits = 5;
sp.BaudRate = 9600;
sp.Parity = Parity.None;
sp.StopBits = StopBits.One;
sp.Open();
sp.ReadTimeout
byte[] bytes = new byte[10];

sp.Read(bytes, 1, 1);

;

//sp.DataReceived += Sp_DataReceived;

//byte[] bytes = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0b11 };
//sp.Write(bytes, 0, bytes.Length);

//Console.Read();

//void Sp_DataReceived(object sender, SerialDataReceivedEventArgs e)
//{
//    Thread.Sleep(100);
//    byte[] bytes = new Byte[100];
//    int count = sp.Read(bytes, 0, sp.BytesToRead);
//}