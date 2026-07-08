using System;
using System.IO;
using TruckSimulatorV.config;

namespace TruckSimulatorV.utils
{
    public static class Logger
    {
        public enum LogType
        {
            INFO,
            WARN,
            ERROR
        }
        public static void SendLog(string message, LogType type = LogType.INFO)
        {
            File.AppendAllText(Constants.LOGS_FILE_PATH, $"[{DateTime.Now}] [{type}] {message}\n");
        }

        public static void Clear()
        {
            File.WriteAllText(Constants.LOGS_FILE_PATH, string.Empty);
        }
    }
}
