using System;
using System.Net.Sockets;
using System.Text;

class Client1
{
    static void Main()
    {
        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        Console.Write("Mesaj gir: ");
        string data = Console.ReadLine();

        Console.WriteLine("Yöntem seç:");
        Console.WriteLine("1 - PARITY");
        Console.WriteLine("2 - 2DPARITY");
        Console.WriteLine("3 - CRC16");
        Console.WriteLine("4 - HAMMING");
        Console.WriteLine("5 - CHECKSUM");


        Console.Write("Seçim: ");
        string choice = Console.ReadLine();

        string method = "";
        string control = "";

        if (choice == "1")
        {
            method = "PARITY";
            control = CalculateParity(data);
        }
        else if (choice == "2")
        {
            method = "2DPARITY";
            control = Calculate2DParity(data);
        }
        else if (choice == "3")
        {
            method = "CRC16";
            control = ComputeCRC16(data);
        }
        else if (choice == "4")
        {
            method = "HAMMING";
            control = GenerateHamming(data);
        }
        else if (choice == "5")
        {
            method = "CHECKSUM";
            control = ComputeChecksum(data);
        }


        else
        {
            Console.WriteLine("Geçersiz seçim");
            return;
        }

        string packet = data + "|" + method + "|" + control;
        byte[] buffer = Encoding.UTF8.GetBytes(packet);
        stream.Write(buffer, 0, buffer.Length);

        stream.Close();
        client.Close();
    }

    // PARITY KISMI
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

    // 2D PARITY KISMI
    static string Calculate2DParity(string data)
    {
        int rows = data.Length;
        int cols = 8;
        int[,] matrix = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            string bin = Convert.ToString(data[i], 2).PadLeft(8, '0');
            for (int j = 0; j < cols; j++)
                matrix[i, j] = bin[j] - '0';
        }

        StringBuilder rowParity = new StringBuilder();
        StringBuilder colParity = new StringBuilder();

        for (int i = 0; i < rows; i++)
        {
            int sum = 0;
            for (int j = 0; j < cols; j++) sum += matrix[i, j];
            rowParity.Append(sum % 2);
        }

        for (int j = 0; j < cols; j++)
        {
            int sum = 0;
            for (int i = 0; i < rows; i++) sum += matrix[i, j];
            colParity.Append(sum % 2);
        }

        return rowParity + "|" + colParity;
    }

    // CRC16 KISMI
    static string ComputeCRC16(string data)
    {
        ushort crc = 0xFFFF;
        ushort poly = 0x1021;

        foreach (byte b in Encoding.ASCII.GetBytes(data))
        {
            crc ^= (ushort)(b << 8);
            for (int i = 0; i < 8; i++)
                crc = (crc & 0x8000) != 0 ? (ushort)((crc << 1) ^ poly) : (ushort)(crc << 1);
        }

        return crc.ToString("X4");
    }

    // HAMMING KISMI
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
    // CHECKSUM KISMI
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
