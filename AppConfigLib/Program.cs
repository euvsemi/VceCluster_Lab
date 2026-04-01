using Newtonsoft.Json.Linq;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Text.Json;

namespace AppConfigLib
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppConfigSource appConfigSource = new AppConfigSource();
        }
    }


    public class AppConfigSource
    {
        private AppConfig _appConfig;
        private JToken _jToken;

        public AppConfigSource()
        {
            _appConfig = new AppConfig();
            _appConfig.Addrs = new Address[2];
            _appConfig.Addrs[0] = new Address()
            {
                IP = "192.168.1.2"
            };

            _jToken = JToken.FromObject(_appConfig);

            var ddddd = _jToken.SelectToken("Addrs[0].IP").ToObject<string>();

            GetConfig((appconfig) => appconfig.Addrs[1].IP);

        }

        //public AppConfig GetConfig()
        //{
        //    string json = JsonSerializer.Serialize(_appConfig);
        //    return JsonSerializer.Deserialize<AppConfig>(json);
        //}

        //public TValue GetConfig<TValue>(string jsonPath)
        //{
        //    return _jToken.SelectToken(jsonPath).ToObject<TValue>();
        //}

        public object GetConfig(Expression<Func<AppConfig,object>> jsonPath)
        {
            var a = jsonPath.Body.ToString();
            return 1;
        }

        //public TValue GetConfig<TValue>(string uniformPath)
        //{

        //}
    }

}
