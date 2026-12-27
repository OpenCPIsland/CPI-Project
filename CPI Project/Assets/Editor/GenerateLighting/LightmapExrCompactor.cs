using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;

internal static class LightmapExrCompactor
{
    private const int Magic = 20000630;
    private const int UnsupportedVersionFlags = 0x1A00;
    private const int HalfType = 1;
    private const int FloatType = 2;
    private const int ZipCompression = 3;
    private const int LinesPerChunk = 16;

    internal static bool Compact(string path)
    {
        byte[] output = Convert(File.ReadAllBytes(path));
        if (output == null)
        {
            return false;
        }

        File.WriteAllBytes(path, output);
        return true;
    }

    private static byte[] Convert(byte[] source)
    {
        if (source.Length < 8
            || BitConverter.ToInt32(source, 0) != Magic
            || (BitConverter.ToInt32(source, 4) & UnsupportedVersionFlags) != 0)
        {
            return null;
        }

        int position = 8;
        int compression = -1;
        int width = 0;
        int height = 0;
        int minY = 0;
        List<int> typeOffsets = new List<int>();

        while (source[position] != 0)
        {
            string name = ReadString(source, ref position);
            ReadString(source, ref position);
            int size = BitConverter.ToInt32(source, position);
            position += 4;

            if (name == "channels")
            {
                int channelPosition = position;
                while (source[channelPosition] != 0)
                {
                    ReadString(source, ref channelPosition);
                    if (BitConverter.ToInt32(source, channelPosition) != FloatType
                        || BitConverter.ToInt32(source, channelPosition + 8) != 1
                        || BitConverter.ToInt32(source, channelPosition + 12) != 1)
                    {
                        return null;
                    }

                    typeOffsets.Add(channelPosition);
                    channelPosition += 16;
                }
            }
            else if (name == "compression")
            {
                compression = source[position];
            }
            else if (name == "dataWindow")
            {
                minY = BitConverter.ToInt32(source, position + 4);
                width = BitConverter.ToInt32(source, position + 8) - BitConverter.ToInt32(source, position) + 1;
                height = BitConverter.ToInt32(source, position + 12) - minY + 1;
            }

            position += size;
        }

        position++;

        if (compression != ZipCompression || typeOffsets.Count == 0 || width <= 0 || height <= 0)
        {
            return null;
        }

        int headerLength = position;
        int chunkCount = (height + LinesPerChunk - 1) / LinesPerChunk;
        int valuesPerLine = width * typeOffsets.Count;
        byte[][] chunks = new byte[chunkCount][];

        Parallel.For(0, chunkCount, index =>
        {
            int chunkPosition = checked((int)BitConverter.ToInt64(source, headerLength + index * 8));
            int line = BitConverter.ToInt32(source, chunkPosition) - minY;
            int packedSize = BitConverter.ToInt32(source, chunkPosition + 4);
            int valueCount = Math.Min(LinesPerChunk, height - line) * valuesPerLine;
            byte[] floats = Unpack(source, chunkPosition + 8, packedSize, valueCount * 4);
            byte[] halves = new byte[valueCount * 2];

            for (int i = 0; i < valueCount; i++)
            {
                ushort half = ToHalf(BitConverter.ToUInt32(floats, i * 4));
                halves[i * 2] = (byte)half;
                halves[i * 2 + 1] = (byte)(half >> 8);
            }

            chunks[index] = Pack(halves);
        });

        using (MemoryStream stream = new MemoryStream())
        using (BinaryWriter writer = new BinaryWriter(stream))
        {
            writer.Write(source, 0, headerLength);
            long offset = headerLength + chunkCount * 8L;
            for (int i = 0; i < chunkCount; i++)
            {
                writer.Write(offset);
                offset += chunks[i].Length + 8;
            }

            for (int i = 0; i < chunkCount; i++)
            {
                int chunkPosition = checked((int)BitConverter.ToInt64(source, headerLength + i * 8));
                writer.Write(BitConverter.ToInt32(source, chunkPosition));
                writer.Write(chunks[i].Length);
                writer.Write(chunks[i]);
            }

            writer.Flush();
            byte[] result = stream.ToArray();
            foreach (int typeOffset in typeOffsets)
            {
                result[typeOffset] = HalfType;
            }

            return result;
        }
    }

    private static string ReadString(byte[] data, ref int position)
    {
        int end = Array.IndexOf(data, (byte)0, position);
        string value = Encoding.ASCII.GetString(data, position, end - position);
        position = end + 1;
        return value;
    }

    private static byte[] Unpack(byte[] source, int start, int packedSize, int rawSize)
    {
        byte[] raw = new byte[rawSize];
        if (packedSize == rawSize)
        {
            Buffer.BlockCopy(source, start, raw, 0, rawSize);
            return raw;
        }

        byte[] encoded = new byte[rawSize];
        using (MemoryStream input = new MemoryStream(source, start + 2, packedSize - 6))
        using (DeflateStream deflate = new DeflateStream(input, CompressionMode.Decompress))
        {
            int total = 0;
            while (total < rawSize)
            {
                int read = deflate.Read(encoded, total, rawSize - total);
                if (read == 0)
                {
                    throw new InvalidDataException("Lightmap EXR data is truncated.");
                }

                total += read;
            }
        }

        for (int i = 1; i < rawSize; i++)
        {
            encoded[i] = (byte)(encoded[i - 1] + encoded[i] - 128);
        }

        int half = (rawSize + 1) / 2;
        for (int i = 0; i < rawSize; i++)
        {
            raw[i] = encoded[(i & 1) == 0 ? i / 2 : half + i / 2];
        }

        return raw;
    }

    private static byte[] Pack(byte[] raw)
    {
        int size = raw.Length;
        int half = (size + 1) / 2;
        byte[] encoded = new byte[size];
        for (int i = 0; i < size; i++)
        {
            encoded[(i & 1) == 0 ? i / 2 : half + i / 2] = raw[i];
        }

        for (int i = size - 1; i > 0; i--)
        {
            encoded[i] = (byte)(encoded[i] - encoded[i - 1] + 128);
        }

        using (MemoryStream output = new MemoryStream())
        {
            output.WriteByte(0x78);
            output.WriteByte(0x9C);
            using (DeflateStream deflate = new DeflateStream(output, CompressionLevel.Optimal, true))
            {
                deflate.Write(encoded, 0, size);
            }

            uint a = 1;
            uint b = 0;
            foreach (byte value in encoded)
            {
                a = (a + value) % 65521;
                b = (b + a) % 65521;
            }

            output.WriteByte((byte)(b >> 8));
            output.WriteByte((byte)b);
            output.WriteByte((byte)(a >> 8));
            output.WriteByte((byte)a);
            return output.Length < size ? output.ToArray() : raw;
        }
    }

    private static ushort ToHalf(uint bits)
    {
        uint sign = (bits >> 16) & 0x8000;
        uint magnitude = bits & 0x7FFFFFFF;
        if (magnitude > 0x7F800000)
        {
            return 0;
        }

        if (magnitude >= 0x477FE000)
        {
            return (ushort)(sign | 0x7BFF);
        }

        if (magnitude < 0x33000000)
        {
            return (ushort)sign;
        }

        int exponent = (int)(magnitude >> 23);
        uint mantissa;
        int shift;
        uint value;
        if (exponent < 113)
        {
            mantissa = (magnitude & 0x7FFFFF) | 0x800000;
            shift = 126 - exponent;
            value = mantissa >> shift;
        }
        else
        {
            mantissa = magnitude - 0x38000000;
            shift = 13;
            value = mantissa >> shift;
        }

        uint remainder = mantissa & ((1u << shift) - 1);
        uint midpoint = 1u << (shift - 1);
        if (remainder > midpoint || (remainder == midpoint && (value & 1) != 0))
        {
            value++;
        }

        return (ushort)(sign | value);
    }
}
