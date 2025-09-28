using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ServerResepts
{
    public partial class Form1 : Form
    {
        public static Form1 Instance;
        public static TcpListener listener;
        public static bool isRunning = false;

        public static List<Recept> receptsList = new List<Recept>
        {
            new Recept("Pasta", new List<string> { "Pasta", "Tomato Sauce", "Cheese" }),
            new Recept("Salad", new List<string> { "Lettuce", "Tomato", "Cucumber", "Dressing" }),
            new Recept("Sandwich", new List<string> { "Bread", "Ham", "Cheese", "Lettuce", "Tomato" })
        };

        public Form1()
        {
            InitializeComponent();
            Instance = this;
        }
        private void Starter_Click(object sender, EventArgs e)
        {
            if (!isRunning)
            {
                listener = new TcpListener(IPAddress.Any, 8000);
                listener.Start();
                isRunning = true;
                Requests.Items.Add("Server Started");
                _ = Task.Run(() => ListenerLoop());
            }
            else
            {
                isRunning = false;
                listener.Stop();
                Requests.Items.Add("Server Stopped");
            }
        }

        private static async Task ListenerLoop()
        {
            while (isRunning)
            {
                try
                {
                    var client = await listener.AcceptTcpClientAsync();
                    _ = Task.Run(() => HandleClient(client));
                }
                catch
                {
                    break;
                }
            }
        }

        private static async Task HandleClient(TcpClient client)
        {
            try
            {
                using var stream = client.GetStream();
                using var reader = new StreamReader(stream);
                using var writer = new StreamWriter(stream) { AutoFlush = true };

                while (client.Connected)
                {
                    string recept = await reader.ReadLineAsync();
                    if (string.IsNullOrEmpty(recept) || recept.ToLower() == "exit")
                    {
                        client.Close();
                        break;
                    }

                    Instance.Requests.Invoke(new Action(() =>
                    {
                        Instance.Requests.Items.Add($"Received: {recept}");
                    }));

                    var ingredients = recept.Split(',').Select(i => i.Trim()).ToList();

                    var foundRecepts = receptsList
                        .Where(r => !ingredients.Except(r.Ingredients, StringComparer.OrdinalIgnoreCase).Any())
                        .ToList();

                    if (foundRecepts.Count > 0)
                    {
                        foreach (var r in foundRecepts)
                        {
                            await writer.WriteLineAsync(r.ToString());
                        }
                    }
                    else
                    {
                        await writer.WriteLineAsync("No matching recipes found.");
                    }
                }
            }
            catch (Exception ex)
            {
                Instance.Requests.Invoke(new Action(() =>
                {
                    Instance.Requests.Items.Add($"Client error: {ex.Message}");
                }));
            }
        }
    }

    public class Recept
    {
        public string Name { get; set; }
        public List<string> Ingredients { get; set; }

        public Recept(string name, List<string> ingredients)
        {
            Name = name;
            Ingredients = ingredients;
        }

        public override string ToString()
        {
            return $"{Name}: {string.Join(", ", Ingredients)}";
        }
    }
}
