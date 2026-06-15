using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightRoutePlanner
{
    public static class Logger
    {
        //private static readonly string _logPath = "flight_search.log";


        private static string _logPath;
        public static void SetPath(string path) => _logPath = path;

        public static void LogError(string message)
        {
            var log = $"[{DateTime.Now}] [ERROR] {message}{Environment.NewLine}";
            File.AppendAllText(_logPath, log);
        }

        public static void LogSearch(string message)
        {
            var log = $"[{DateTime.Now}] [SEARCH] {message}{Environment.NewLine}";
            File.AppendAllText(_logPath, log);
        }
    }
}
