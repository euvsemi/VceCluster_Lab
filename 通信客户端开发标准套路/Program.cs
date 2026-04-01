// See https://aka.ms/new-console-template for more information


using Microsoft.Extensions.Logging;
using Npgsql;
using SuperSocket.Client;
using SuperSocket.ProtoBase;
using System.Buffers;
using System.Data;
using System.Net;
using System.Text;
using System.Windows.Input;



using IDbConnection conn = new NpgsqlConnection();

IDbCommand command = new NpgsqlCommand("SELCT * FROM emplyees");

command.ExecuteNonQuery();

conn.Open();
conn.Close();

var client = new SuperSocket.Client.EasyClient<MyPackage>(new MyTerminatorReceiveFilter(),Handler);

client.ConnectAsync();
client.Close();
client.SendAsync();

async Task Handler(MyPackage package)
{
    throw new NotImplementedException();
}

#region TcpClient
class MyTerminatorReceiveFilter : TerminatorPipelineFilter<MyPackage>
{
    public MyTerminatorReceiveFilter() : base(Encoding.UTF8.GetBytes(Environment.NewLine))
    {
    }

    public override MyPackage Filter(ref SequenceReader<byte> reader)
    {
        return base.Filter(ref reader);
    }

    protected override MyPackage DecodePackage(ref ReadOnlySequence<byte> buffer)
    {
        return base.DecodePackage(ref buffer);
    }

    public override void Reset()
    {
        base.Reset();
    }
}

class MyPackage : StringPackageInfo
{
    
} 
#endregion


// 协议包格式 PackageInfo
// 如何过滤包 Filter
// Open Close Send，Receive事件 Connection
// Handler Command

// Client // 传入3个服务对象






