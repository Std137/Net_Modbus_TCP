using System;
using System.Net.Sockets;
using System.Text;

byte[] request = Convert.FromHexString("000100000006100200FF0001");

using var client = new TcpClient("127.0.0.1", 502);
using NetworkStream stream = client.GetStream();

stream.Write(request);

byte[] buffer = new byte[1024];
int bytesRead = stream.Read(buffer);

// С 9-го байта начинаются данные строки
string text = Encoding.UTF8.GetString(buffer, 9, bytesRead - 9);
Console.WriteLine("Получен ответ от ведомого:");
Console.WriteLine(text);
Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey(true);