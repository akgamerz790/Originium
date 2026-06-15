using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;

using OriginiumClient.RecruitmentNegotiation;

namespace OriginiumClient;

internal class Program
{
    public static TcpClient _OriginiumClient = new TcpClient();

    public static string _ServerAddress = "127.0.0.1";
    public static int _ServerPort = 25565;

    public static async Task Main(string[] args)
    {
        await _OriginiumClient.ConnectAsync(_ServerAddress, _ServerPort);
        NetworkStream _OriginiumStream = _OriginiumClient.GetStream();

        _OriginiumStream.Write(DeploymentDirective._Handshake);
        _OriginiumStream.Write(Login.LoginStartPacket._LoginStartPacket);

        byte[] receiveBuffer = new byte[4096];

        // Read the incoming response bytes from the server
        int bytesRead = await _OriginiumStream.ReadAsync(receiveBuffer, 0, receiveBuffer.Length);

        if (bytesRead > 0)
        {
            // Resize array to exactly what was received
            byte[] rawPayload = new byte[bytesRead];
            Array.Copy(receiveBuffer, rawPayload, bytesRead);

            // Convert the byte array to a clean space-separated hex string
            string hexDump = BitConverter.ToString(rawPayload).Replace("-", " ");

            // Save the raw dump to a text file
            await File.WriteAllTextAsync("packet_dump.txt", hexDump);

            Console.WriteLine($"Successfully dumped {bytesRead} raw bytes to packet_dump.txt");
            Console.WriteLine($"Content: {hexDump}");
        }
        else
        {
            Console.WriteLine("Server closed the connection without responding.");
        }

        // Packet 2: Status Request (Triggers the server response)
        //byte[] statusRequest = [0x01, 0x00];
        //_OriginiumStream.Write(statusRequest, 0, statusRequest.Length);

        Console.WriteLine("Hello, Talos II!");
    }
}
