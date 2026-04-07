using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace Kanban.Network
{
    public class TcpJsonClient
    {
        private readonly string host;
        private readonly int port;

        public TcpJsonClient(string hostAddress, int portNumber)
        {
            host = hostAddress;
            port = portNumber;
        }

        public string Send(string requestJson)
        {
            TcpClient client = null;
            NetworkStream stream = null;
            StreamReader reader = null;
            StreamWriter writer = null;

            try
            {
                client = new TcpClient();
                client.Connect(host, port);

                stream = client.GetStream();
                reader = new StreamReader(stream, Encoding.UTF8);
                writer = new StreamWriter(stream, Encoding.UTF8);

                writer.AutoFlush = true;
                writer.WriteLine(requestJson);

                string responseJson = reader.ReadLine();

                if (string.IsNullOrWhiteSpace(responseJson))
                    return string.Empty;

                return responseJson;
            }
            catch (Exception ex)
            {
                throw new Exception("서버 통신 중 오류가 발생했습니다. " + ex.Message);
            }
            finally
            {
                if (writer != null)
                    writer.Close();

                if (reader != null)
                    reader.Close();

                if (stream != null)
                    stream.Close();

                if (client != null)
                    client.Close();
            }
        }
    }
}