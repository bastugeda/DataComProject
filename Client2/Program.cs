using System;
using System.Net.Sockets;
using System.Text;

class Client2
{
    static void Main()
    {
        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        byte[] buffer = new byte[1024];
        int len = stream.Read(buffer, 0, buffer.Length);
        string packet = Encoding.UTF8.GetString(buffer, 0, len);

        string[] parts = packet.Split('|');
        string data = parts[0];
        string method = parts[1];
        string received = parts[2];

        string computed = "";

        if (method == "PARITY")
            computed = CalculateParity(data);
        else if (method == "2DPARITY")
            computed = Calculate2DParity(data);
        else if (method == "CRC16")
            computed = ComputeCRC16(data);
        else if (method == "HAMMING")
            computed = GenerateHamming(data);
        else if (method == "CHECKSUM")
            computed = ComputeChecksum(data);

        Console.WriteLine("Received Data : " + data);
        Console.WriteLine("Method : " + method);
        Console.WriteLine("Sent Check Bits : " + received);
        Console.WriteLine("Computed Check Bits : " + computed);

        Console.WriteLine(received == computed
            ? "Status : DATA CORRECT"
            : "Status : DATA CORRUPTED");

        stream.Close();
        client.Close();
        Console.ReadLine();
    }

    static string CalculateParity(string data)
    {
        StringBuilder sb = new StringBuilder();
        foreach (char c in data)
        {
            int ones = Convert.ToString(c, 2).Replace("0", "").Length;
            sb.Append(ones % 2 == 0 ? '0' : '1');
        }
        return sb.ToString();
    }

    static string Calculate2DParity(string data)
    {
        int rows = data.Length, cols = 8;
        int[,] m = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            string bin = Convert.ToString(data[i], 2).PadLeft(8, '0');
            for (int j = 0; j < cols; j++)
                m[i, j] = bin[j] - '0';
        }

        StringBuilder r = new StringBuilder();
        StringBuilder c = new StringBuilder();

        for (int i = 0; i < rows; i++)
        {
            int s = 0;
            for (int j = 0; j < cols; j++) s += m[i, j];
            r.Append(s % 2);
        }

        for (int j = 0; j < cols; j++)
        {
            int s = 0;
            for (int i = 0; i < rows; i++) s += m[i, j];
            c.Append(s % 2);
        }

        return r + "|" + c;
    }

    static string ComputeCRC16(string data)
    {
        ushort crc = 0xFFFF, poly = 0x1021;

        foreach (byte b in Encoding.ASCII.GetBytes(data))
        {
            crc ^= (ushort)(b << 8);
            for (int i = 0; i < 8; i++)
                crc = (crc & 0x8000) != 0 ? (ushort)((crc << 1) ^ poly) : (ushort)(crc << 1);
        }

        return crc.ToString("X4");
    }
    static string GenerateHamming(string data)
    {
        StringBuilder result = new StringBuilder();

        foreach (char c in data)
        {
            string bin = Convert.ToString(c, 2).PadLeft(8, '0');

            result.Append(EncodeHamming4(bin.Substring(0, 4)));
            result.Append(EncodeHamming4(bin.Substring(4, 4)));
        }

        return result.ToString();
    }

    static string EncodeHamming4(string d)
    {
        int d1 = d[0] - '0';
        int d2 = d[1] - '0';
        int d3 = d[2] - '0';
        int d4 = d[3] - '0';

        int p1 = d1 ^ d2 ^ d4;
        int p2 = d1 ^ d3 ^ d4;
        int p3 = d2 ^ d3 ^ d4;

        return $"{p1}{p2}{d1}{p3}{d2}{d3}{d4}";
    }
    static string ComputeChecksum(string data)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(data);
        int sum = 0;

        for (int i = 0; i < bytes.Length; i += 2)
        {
            int word = bytes[i] << 8;
            if (i + 1 < bytes.Length)
                word += bytes[i + 1];

            sum += word;

            while ((sum >> 16) != 0)
                sum = (sum & 0xFFFF) + (sum >> 16);
        }

        ushort checksum = (ushort)~sum;
        return checksum.ToString("X4");
    }

}
