using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using KanbanServer.Handlers;

namespace KanbanServer.Network
{
    public class TcpJsonServer
    {
        private readonly int port;
        private readonly MessageHandler messageHandler;
        private TcpListener listener;
        private bool isRunning;

        public TcpJsonServer(int portNumber)
        {
            port = portNumber;
            messageHandler = new MessageHandler();
        }

        public void Start()
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            isRunning = true;

            while (isRunning)
            {
                TcpClient client = listener.AcceptTcpClient();
                Thread thread = new Thread(() => HandleClient(client));
                thread.IsBackground = true;
                thread.Start();
            }
        }

        private void HandleClient(TcpClient client) //접속한 클라이언트
        {
            NetworkStream stream = null; //통로
            StreamReader reader = null; //클라이언트가 보낸 JSON문장 읽기
            StreamWriter writer = null; //서버가 클라에게 JSON문자열 전송

            try
            {
                stream = client.GetStream();
                reader = new StreamReader(stream, Encoding.UTF8);
                writer = new StreamWriter(stream, Encoding.UTF8);

                writer.AutoFlush = true;

                string requestJson = reader.ReadLine();

                if (string.IsNullOrWhiteSpace(requestJson))
                    return;

                string responseJson = messageHandler.Handle(requestJson);
                writer.WriteLine(responseJson);
            }
            catch (Exception ex)
            {
                Console.WriteLine("클라이언트 처리 중 오류: " + ex.Message);
            }
            finally
            {
                if (stream != null)
                    stream.Close();

                if (reader != null)
                    reader.Close();
                
                if (writer != null)
                    writer.Close();

                client.Close();
            }
        }
    }
}