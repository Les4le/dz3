using System.Net.Sockets;
using System.Text;

namespace Client
{
    public partial class Form1 : Form
    {
        TcpClient client;
        StreamReader reader;
        StreamWriter writer;

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            client = new TcpClient();
            await client.ConnectAsync("127.0.0.1", 7777);

            var stream = client.GetStream();
            reader = new StreamReader(stream, Encoding.UTF8);
            writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            lstMessages.Items.Add("Підключено до сервера");

            _ = ListenServer();
        }

        private async Task ListenServer()
        {
            try
            {
                while (true)
                {
                    string msg = await reader.ReadLineAsync();
                    if (msg == null) break;

                    Invoke(new Action(() =>
                    {
                        lstMessages.Items.Add(msg);
                    }));
                }
            }
            catch { }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (writer == null) return;

            string guess = txtGuess.Text;
            await writer.WriteLineAsync(guess);

            txtGuess.Clear();
        }
    }
}
