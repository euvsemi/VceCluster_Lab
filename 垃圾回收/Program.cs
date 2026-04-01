using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 垃圾回收
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SerialPort sp = new SerialPort();
            sp.StopBits = StopBits.None;

        }

    }
}
