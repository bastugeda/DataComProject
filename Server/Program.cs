using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static Random rnd = new Random();

    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Loopback, 5000);
        server.Start();
        Console.WriteLine("Server çalışıyor");

        TcpClient c1 = server.AcceptTcpClient();
        NetworkStream s1 = c1.GetStream();

        byte[] buffer = new byte[1024];
        int len = s1.Read(buffer, 0, buffer.Length);
        string packet = Encoding.UTF8.GetString(buffer, 0, len);

        string[] parts = packet.Split('|');
        string data = parts[0];
        string method = parts[1];
        string control = parts[2];

        Console.WriteLine("Gelen veri        : " + data);

        int error = rnd.Next(1, 5);
        string applied = "";

        switch (error)
        {
            case 1:
                applied = "Bit Flip";
                char[] bits = Convert.ToString(data[0], 2).PadLeft(8, '0').ToCharArray();
                bits[0] = bits[0] == '1' ? '0' : '1';
                data = ((char)Convert.ToInt32(new string(bits), 2)) + data.Substring(1);
                break;

            case 2:
                applied = "Character Substitution";
                int i = rnd.Next(data.Length);
                data = data.Substring(0, i) + 'Z' + data.Substring(i + 1);
                break;

            case 3:
                applied = "Character Deletion";
                data = data.Remove(rnd.Next(data.Length), 1);
                break;

            case 4:
                applied = "Random Insertion";
                data = data.Insert(rnd.Next(data.Length), "X");
                break;
        }

        Console.WriteLine("Applied Error     : " + applied);
        Console.WriteLine("Bozulmuş veri     : " + data);

        TcpClient c2 = server.AcceptTcpClient();
        NetworkStream s2 = c2.GetStream();

        string newPacket = data + "|" + method + "|" + control;
        byte[] outBuf = Encoding.UTF8.GetBytes(newPacket);
        s2.Write(outBuf, 0, outBuf.Length);

        s1.Close(); s2.Close();
        c1.Close(); c2.Close();
        server.Stop();

        Console.WriteLine("Server kapandı");
        Console.ReadLine();
    }
}
