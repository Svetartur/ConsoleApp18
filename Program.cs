using System.Text;
using System.Text.RegularExpressions;

namespace ConsoleApp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (FileStream fs = new FileStream("test.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite))
            {

                byte[] data = Encoding.UTF8.GetBytes("Hello, World!");

                fs.Write(data, 0, data.Length);

                fs.Position = 0;

                int buf;
                do
                {
                    buf = fs.ReadByte();

                    if (buf == -1) break;

                    Console.Write(Convert.ToChar(buf));
                } while (true);
                Console.WriteLine();

                fs.Position = 0;

                byte[] buffer = new byte[(int)fs.Length];
                fs.Read(buffer, 0, buffer.Length);
                Console.WriteLine(Encoding.UTF8.GetString(buffer));
            }

            using (StreamWriter sw = new StreamWriter("test2.txt"))
            {
                sw.WriteLine("Hello, World!");
            }

            using (StreamReader sr = new StreamReader("test2.txt"))
            {
                Console.WriteLine(Convert.ToChar(sr.Read()));
                Console.WriteLine(sr.ReadLine());
                Console.WriteLine(sr.ReadToEnd());
            }

            using (FileStream fs = new("bynary.dat", FileMode.OpenOrCreate))
            {
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write(123);
                    bw.Write("Hello!");
                    bw.Write(15.4);
                }
            }
            using (FileStream fs = new("bynary.dat", FileMode.Open))
            {
                using (BinaryReader br = new BinaryReader(fs))
                {
                    Console.WriteLine(br.ReadInt32());
                    Console.WriteLine(br.ReadString());
                    Console.WriteLine(br.ReadDouble());
                }
            }

            DirectoryInfo dir = new DirectoryInfo(".");
            if (dir.Exists)
            {
                Console.WriteLine($"Full path:\n {dir.FullName}");
                Console.WriteLine($"Create time: {dir.CreationTime:f}");

                Console.WriteLine("Files: ");
                FileInfo[] files = dir.GetFiles();
                foreach (FileInfo file in files)
                {
                    Console.WriteLine($"{file.Name} - {file.Length} bytes");
                }
            }

            if (!Directory.Exists("./test"))
            {
                Directory.CreateDirectory("./test");
            }

            Directory.Delete("./test");

            string[] fileNames = Directory.GetFiles(".");

            foreach (string file in fileNames)
            {
                Console.WriteLine(file);
            }

            if (File.Exists("test.txt"))
            {
                File.Delete("test.txt");
                string allFile = File.ReadAllText("test2.txt");
                Console.WriteLine(allFile);
            }


            string pattern = @"^([a-z0-9_-]+\.)*[a-z0-9_-]+@[a-z0-9_-]+(\.[a-z0-9_-]+)\.[a-z]{2,6}$";

            Console.WriteLine("Enter your email: ");
            string email = Console.ReadLine();
            Regex regex = new Regex(pattern);

            if (regex.IsMatch(email))
            {
                Console.WriteLine("Email confirmed");
            }
            else
            {
                Console.WriteLine("Ti invalid");
            }
        }
    }
}
