using System;
using System.Buffers.Binary;
using System.IO;
using System.Numerics;

namespace KmyTarkovConfiguration.Helpers
{
    internal static class Crc32CHelper
    {
        public static uint Compute(string filePath)
        {
            return Compute(File.ReadAllBytes(filePath));
        }

        public static uint Compute(byte[] bytes)
        {
            var crc = uint.MaxValue;

            var index = 0;

            for (; index <= bytes.Length - sizeof(ulong); index += sizeof(ulong))
            {
                crc = BitOperations.Crc32C(crc, BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(index)));
            }

            for (; index < bytes.Length; index++)
            {
                crc = BitOperations.Crc32C(crc, bytes[index]);
            }

            return ~crc;
        }
    }
}
