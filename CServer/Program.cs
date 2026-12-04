using System.Net;
using System.Net.Sockets;
using System.Text;

int port = 502;
const byte SlaveUnitId = 0x10;
string path = AppContext.BaseDirectory;
using var cts = new CancellationTokenSource();

async Task<byte[]> ReadExactAsync(NetworkStream stream, int count)
{
    var buffer = new byte[count];
    int offset = 0;
    while (offset < count)
    {
        int read = await stream.ReadAsync(buffer.AsMemory(offset, count - offset));
        if (read == 0) throw new IOException("Соединение сброшено");
        offset += read;
    }
    return buffer;
}
static byte[] Request(byte[] mbap, byte[] pdu, string _path)
{
    byte[] pathBytes = Encoding.UTF8.GetBytes(_path);
    int length = pathBytes.Length + 3;
    var frame = new List<byte>
            {
                mbap[0], mbap[1],
                0x00, 0x00,
                (byte)(length >> 8), (byte)length,
                mbap[6],
                pdu[0],
                (byte)pathBytes.Length
            };
    frame.AddRange(pathBytes);
    return frame.ToArray();
}

Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

try
{
    IPEndPoint ipPoint = new IPEndPoint(IPAddress.Any, port);
    using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    socket.Bind(ipPoint);
    socket.Listen(4);
    Console.WriteLine("Сервер запущен. Ожидание подключений...");
    while (!cts.Token.IsCancellationRequested)
    {
        using Socket client = await socket.AcceptAsync(cts.Token);
        Console.WriteLine($"Адрес подключенного клиента: {client.RemoteEndPoint}");
        using NetworkStream _stream = new NetworkStream(client);
        var headerRead = await ReadExactAsync(_stream, 7);
        int length = (headerRead[4] << 8) | headerRead[5];
        var pduRead = await ReadExactAsync(_stream, length - 1);
        if (headerRead[6] == SlaveUnitId)
        {
            await _stream.WriteAsync(Request(headerRead, pduRead, path));
        }
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("Приём подключений остановлен.");
}
catch (Exception ex)   // один общий catch для всех ошибок
{
    Console.WriteLine($"Ошибка сервера: {ex.Message}");
}
finally
{
    Console.WriteLine("Все соединения закрыты. Сервер остановлен.");
}