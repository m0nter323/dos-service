using DOS;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        var config = Utils.LoadConfig("configuration.cfg");
        string ip = config.ContainsKey("ip") ? config["ip"] : "1.1.1.1";
        int port = config.ContainsKey("port") && int.TryParse(config["port"], out int p) ? p : 8080;
        int intervalSec = config.ContainsKey("interval") && int.TryParse(config["interval"], out int i) ? i : 5;

        Logger.Initialize();

        string startMsg = $"connect to {ip}:{port}...";
        pConsole.ExecuteString(startMsg);

        pConsole.ExecuteString("logger initialize");

        while (true)
        {
            TcpClient client = null;
            try
            {
                client = new TcpClient();
                string tryMsg = $"[{DateTime.Now:HH:mm:ss}] pConsole->ExecuteString(dos->connect)  ";
                pConsole.Write(tryMsg);

                client.Connect(ip,port);
            }
            catch (Exception ex)
            {
                string errorMsg = $"error: {ex.Message}";
                pConsole.ExecuteString(errorMsg);
            }
            finally
            {
                if (client != null && client.Connected)
                {
                    client.Close();
                    string disconnectMsg = $"pConsole->ExecuteString(dos->disconnect). wait {intervalSec} sec...";
                    pConsole.ExecuteString(disconnectMsg);
                }
                else
                {
                    string failMsg = $"pConsole->ExecuteString(disconnect->connect). next try in {intervalSec} ";
                    pConsole.ExecuteString(failMsg);
                }
            }

            Thread.Sleep((int)(intervalSec * 1000));
        }
    }

    public static class pConsole
    {
        public static void ExecuteString(string text)
        {
            Console.WriteLine(text);
            Logger.Log(text);
        }

        public static void Write(string text)
        {
            Console.Write(text);
            Logger.Log(text);
        }
    }
}