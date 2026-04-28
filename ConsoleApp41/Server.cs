using System.Net.Sockets;
using System.Net;
using System.Text;

namespace ConsoleApp41
{
public class Server
    {
        static List<TcpClient> clients = new List<TcpClient>();
        static int secretNumber;
        static bool gameOver = false;

        static async Task HandleClient(TcpClient client)
        {
            clients.Add(client);

            var endpoint = client.Client.RemoteEndPoint.ToString();

            using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            Console.WriteLine($"Гравець підключився: {endpoint}");

            try
            {
                while (!gameOver)
                {
                    string input = await reader.ReadLineAsync();
                    if (input == null) break;

                    if (!int.TryParse(input, out int guess))
                    {
                        await writer.WriteLineAsync("Некоректне число");
                        continue;
                    }

                    if (guess < secretNumber)
                    {
                        await writer.WriteLineAsync("Занадто мало");
                    }
                    else if (guess > secretNumber)
                    {
                        await writer.WriteLineAsync("Занадто багато");
                    }
                    else
                    {
                        string winMsg = $"Гравець із {endpoint} переміг!";
                        Console.WriteLine(winMsg);

                        await Broadcast(winMsg);
                        gameOver = true;
                        break;
                    }
                }
            }
            catch { }
            finally
            {
                client.Close();
                clients.Remove(client);
            }
        }

        static async Task Broadcast(string message)
        {
            foreach (var client in clients)
            {
                try
                {
                    var writer = new StreamWriter(client.GetStream(), Encoding.UTF8) { AutoFlush = true };
                    await writer.WriteLineAsync(message);
                }
                catch { }
            }
        }

        static async Task Main()
        {
            TcpListener server = new TcpListener(IPAddress.Any, 7777);
            server.Start();

            secretNumber = new Random().Next(1, 101);

            Console.WriteLine("Сервер запущено на порті 7777");
            Console.WriteLine($"(Для тесту) Загадане число: {secretNumber}");

            while (!gameOver)
            {
                var client = await server.AcceptTcpClientAsync();
                _ = HandleClient(client);
            }

            Console.WriteLine("Гру завершено");
            server.Stop();
        }
    }
}
