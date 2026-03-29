using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace HashPathThreads
{
    public partial class Form1 : Form
    {
        [DllImport("kernel32.dll")]
        static extern bool AllocConsole();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnHash_Click(object sender, EventArgs e)
        {
            CancellationTokenSource cts = new CancellationTokenSource();

            Thread thread = new Thread(() =>
            {
                string result = HashPath(txtInput.Text, cts.Token);

                Invoke(new Action(() =>
                {
                    lblShowHash.Text = result;
                }));
            });

            thread.Start();
        }

        static string HashPath(string path, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return null;
            }

            if (!File.Exists(path))
            {
                return null;
            }

            using (SHA256 sha256 = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
            {
                byte[] hashBytes = sha256.ComputeHash(stream);
                string hash = Convert.ToBase64String(hashBytes);

                string hashFilePath = Path.Combine(
                    Path.GetDirectoryName(path)!,
                    Path.GetFileNameWithoutExtension(path) + "_hash.txt"
                );

                File.WriteAllText(hashFilePath, hash);

                Console.WriteLine(hash);

                return Convert.ToBase64String(hashBytes);
            }
        }

        bool consoleCreated = false;

        private void btnShowConsole_Click(object sender, EventArgs e)
        {
            if (!consoleCreated)
            {
                AllocConsole();
                consoleCreated = true;
            }

            new Thread(() => ConsoleLogic.Run()).Start();
        }
    }
}
