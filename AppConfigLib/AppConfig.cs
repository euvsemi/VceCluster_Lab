using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppConfigLib
{
    public class AppConfig
    {
        public string Module { get; set; }
        public bool IsInstall { get; set; }
        public Address[] Addrs { get; set; }
    }

    public class Address
    {
        public string IP { get; set; }
        public int Port { get; set; }
    }
}