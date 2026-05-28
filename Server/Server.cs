using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Server
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Ожидание подключения WPF приложения...\n");

            TcpListener listener = new TcpListener(IPAddress.Any, 8888);
            listener.Start();

            Console.WriteLine("=== СЕРВЕР Finance App ===");
            Console.WriteLine("Сервер запущен на порту 8888");

            Console.Write("Введите логин пользователя: ");
            string login = Console.ReadLine();

            Console.Write("Введите email пользователя: ");
            string email = Console.ReadLine();

            Console.WriteLine($"\nДанные сохранены: {login} | {email}");


            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                new Thread(() => HandleClient(client, login, email)).Start();
            }
        }

        static void HandleClient(TcpClient client, string login, string email)
        {
            try
            {
                NetworkStream stream = client.GetStream();

                string msg = ReadMessage(stream);
                Console.WriteLine("Получено: " + msg);

                if (msg == "GET_USER_DATA")
                {
                    string response = $"DATA|{login}|{email}";
                    WriteMessage(stream, response);
                    Console.WriteLine($"Отправлены данные пользователя: {login}, {email}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            finally
            {
                client.Close();
            }
        }

        static string ReadMessage(NetworkStream stream)
        {
            StringBuilder sb = new StringBuilder();
            int b;

            while ((b = stream.ReadByte()) != -1)
            {
                if (b == '\n') break;
                sb.Append((char)b);
            }

            return sb.ToString();
        }

        static void WriteMessage(NetworkStream stream, string msg)
        {
            byte[] data = Encoding.UTF8.GetBytes(msg + "\n");
            stream.Write(data, 0, data.Length);
        }
    }
}