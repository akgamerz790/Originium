using System;
using System.Collections.Generic;
using System.Text;

namespace OriginiumClient.RecruitmentNegotiation;

internal static class DeploymentDirective
{
    public static byte[] _Handshake = [
        // LENGTH PREFIX (VarInt) = 16 (0x10)
        0x10,

        // Packet ID (Handshake)
        0x00,

        // Protocol version: 775
        0x87, 0x06,

        // String "localhost"
        0x09,                   // Length = 9
        0x31, 0x32, 0x37, 0x2E, 0x30, 0x2E, 0x30, 0x2E, 0x31,

        // Port: 25565
        0x63, 0xDD,

        // Next state: 1 (status)
        0x02
    ];
}
