using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;

namespace HashPathThreads
{
    public static class ConsoleLogic
    {
        public static void Run()
        {
            Console.Write("Enter Text: ");
            string input = Console.ReadLine()!;

            CancellationTokenSource cts = new CancellationTokenSource();
            Thread thread = new Thread(() => HashPath(input, cts.Token));

            thread.Start();

        }

        static void HashPath(string path, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine("Thread work is cancelled.");
                return;
            }

            if (!File.Exists(path))
            {
                Console.WriteLine("File not found");
                return;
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
            }
        }

    }
}
