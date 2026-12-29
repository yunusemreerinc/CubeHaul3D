using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using CubeHaul.Levels.Images;

namespace CubeHaul.LevelPack
{
    /// <summary>
    /// The same picture as <see cref="PngCodec.Encode"/> in less than half the bytes: a palette instead of four bytes a pixel.
    /// The shelf keeps two pictures for each of its ten thousand levels, and every redrawn one stays in the repository's
    /// history. A picture of more than 256 colours, or one that is not opaque, is written by <see cref="PngCodec"/>.
    /// </summary>
    static class SmallPng
    {
        static readonly byte[] Signature = { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a };

        static readonly uint[] CrcTable = MakeCrcTable();

        static uint[] MakeCrcTable()
        {
            var table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xedb88320u ^ (c >> 1) : c >> 1;
                table[n] = c;
            }
            return table;
        }

        public static byte[] Encode(RgbaImage image)
        {
            var index = new Dictionary<int, byte>();
            var palette = new List<byte>();
            int stride = image.Width + 1;
            var raw = new byte[stride * image.Height];
            for (int y = 0, i = 0; y < image.Height; y++)
                for (int x = 0; x < image.Width; x++, i += 4)
                {
                    int color = image.Rgba[i] << 16 | image.Rgba[i + 1] << 8 | image.Rgba[i + 2];
                    if (image.Rgba[i + 3] != 255) return PngCodec.Encode(image);
                    if (!index.TryGetValue(color, out byte n))
                    {
                        if (index.Count == 256) return PngCodec.Encode(image);
                        index[color] = n = (byte)index.Count;
                        palette.AddRange(new[] { image.Rgba[i], image.Rgba[i + 1], image.Rgba[i + 2] });
                    }
                    raw[y * stride + 1 + x] = n;
                }
            using var file = new MemoryStream();
            file.Write(Signature);
            var header = new byte[13];
            BinaryPrimitives.WriteInt32BigEndian(header, image.Width);
            BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), image.Height);
            header[8] = 8;
            header[9] = 3;
            Chunk(file, "IHDR", header);
            Chunk(file, "PLTE", palette.ToArray());
            using var data = new MemoryStream();
            using (var z = new ZLibStream(data, CompressionLevel.SmallestSize, true)) z.Write(raw);
            Chunk(file, "IDAT", data.ToArray());
            Chunk(file, "IEND", Array.Empty<byte>());
            return file.ToArray();
        }

        static void Chunk(Stream file, string type, byte[] body)
        {
            var chunk = new byte[body.Length + 12];
            BinaryPrimitives.WriteInt32BigEndian(chunk, body.Length);
            Encoding.ASCII.GetBytes(type, chunk.AsSpan(4));
            body.CopyTo(chunk, 8);
            uint crc = 0xffffffff;
            foreach (byte b in chunk.AsSpan(4, body.Length + 4)) crc = CrcTable[(byte)(crc ^ b)] ^ (crc >> 8);
            BinaryPrimitives.WriteUInt32BigEndian(chunk.AsSpan(body.Length + 8), ~crc);
            file.Write(chunk);
        }
    }
}
