using System.Net.Sockets;

namespace ClientRecepts
{
    public partial class Form1 : Form
    {
        public static Form1 Instance;
        public static TcpClient client = new TcpClient();
        private static StreamWriter writer;
        private static StreamReader reader;

        public Form1()
        {
            InitializeComponent();
            Instance = this;
            ConnectToServerAsync();
        }

        private async void ConnectToServerAsync()
        {
            try
            {
                await client.ConnectAsync("127.0.0.1", 8000);
                var stream = client.GetStream();
                writer = new StreamWriter(stream) { AutoFlush = true };
                reader = new StreamReader(stream);
                MessageBox.Show("Connected to server");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}");
            }
        }

        private void SendBtn_Click(object sender, EventArgs e)
        {
            _ = SendDataAsync();
        }

        private static async Task SendDataAsync()
        {
            try
            {
                string recept = Instance.textBox1.Text;
                await writer.WriteLineAsync(recept);
                string response = await reader.ReadLineAsync();

                Instance.Reciver.Invoke(new Action(() =>
                {
                    Instance.Reciver.Items.Add($"Received: {response}");
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }

}
