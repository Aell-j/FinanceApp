using System.Configuration;
using System.Data;
using System.Net.Sockets;
using System.Text;
using System.Windows;

namespace FinanceApp
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            try
            {
                base.OnStartup(e);

                TcpClient client = new TcpClient();
                await client.ConnectAsync("127.0.0.1", 8888);

                NetworkStream stream = client.GetStream();

                string request = "GET_USER_DATA\n";
                byte[] requestData = Encoding.UTF8.GetBytes(request);
                await stream.WriteAsync(requestData, 0, requestData.Length);

                byte[] buffer = new byte[1024];
                int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                string response = Encoding.UTF8.GetString(buffer, 0, bytes).Trim();

                client.Close();

                if (response.StartsWith("DATA|"))
                {
                    string[] parts = response.Split('|');
                    string login = parts.Length > 1 ? parts[1] : "Пользователь";
                    string email = parts.Length > 2 ? parts[2] : "email@example.com";

                    MainWindow mainWindow = new MainWindow(login, email);
                    mainWindow.Show();
                }
                else
                {
                    MessageBox.Show("Неверный ответ от сервера");
                    Shutdown();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к серверу: {ex.Message}");
                Shutdown();
            }
        }
    }
}
