using System;
using System.Collections.Generic;
using System.Text;

namespace OriginiumClient.Login
{
    internal static class LoginStartPacket
    {

        public static byte[] _LoginStartPacket = new byte[]
        {
            // Length prefix (VarInt: 30)
            0x1E,
    
            // Packet ID: Login Start (0)
            0x00,
    
            // Username length: 12
            0x0C,
    
            // "akgamerz_790"
            0x61, 0x6B, 0x67, 0x61, 0x6D, 0x65, 0x72, 0x7A, 0x5F, 0x37, 0x39, 0x30,
    
            // UUID (16 bytes)
            0xB8, 0x46, 0x7E, 0x44, 0x5F, 0xF7, 0x4F, 0x4D,
            0xA6, 0x27, 0xA5, 0xE1, 0xD2, 0x5D, 0xCF, 0xB1
        };
    }
}
