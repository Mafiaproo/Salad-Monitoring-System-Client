using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using WebSocketSharp;
using WebSocketSharp.Net;
using WebSocketSharp.Server;

namespace SaladMS_Client
{
    class Program
    {
        static void Main(string[] args)
        {
            // Lancement du thread de heartbeat
            Thread hbThread = new Thread(new ThreadStart(HeartBeatLoop));
            hbThread.Start();

            //Process[] salad_process = Process.GetProcessesByName("salad.exe");
            //salad_process[0].Kill();

            WebSocket client = new WebSocket("ws://127.0.0.1:5670/monitoring");

            client.Connect();

            client.SetCookie(new Cookie("auth", "cettecleestimportante"));

            Console.ReadKey(true);

            
        }

        private static void HeartBeatLoop()
        {
            WebSocket hbclient = new WebSocket("ws://127.0.0.1:5670/ping");

            hbclient.Connect();

            while(hbclient.IsAlive)
            {
                hbclient.Send("");

                Console.WriteLine("Heartbeat Sended !");

                Thread.Sleep(10000);
            }

            hbclient.Close();
        }
    }
}
