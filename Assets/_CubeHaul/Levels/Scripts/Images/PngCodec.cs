using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace CubeHaul.Levels.Images
{
    /// <summary>An image's pixels: 8-bit RGBA, rows from the top.</summary>
    public sealed class RgbaImage
    {
        public RgbaImage(int width, int height, byte[] rgba)
        {
            if (width < 1 || height < 1) throw new ArgumentOutOfRangeException(nameof(width), "at least 1 x 1");
            if (rgba == null || rgba.Length != width * height * 4) throw new ArgumentException("rgba must hold width x height pixels", nameof(rgba));
            Width = width;
            Height = height;
            Rgba = rgba;
        }

        public int Width { get; }
        public int Height { get; }
        /// <summary>R, G, B, A per pixel, row 0 at the top.</summary>
        public byte[] Rgba { get; }
    }

    /// <summary>
    /// PNG without an engine (Task 22): the level pack's source pictures are read and its previews written the same way
    /// in Unity and in the command-line tools. Reads non-interlaced PNGs of 8 bits per channel (gray, gray + alpha,
    /// RGB, RGBA) and palette PNGs of 1, 2, 4 or 8 bits (with tRNS); writes 8-bit RGBA. Colors are taken as stored:
    /// no gamma or color profile is applied (Unity's Texture2D.LoadImage applies none either).
    /// </summary>
    public static class PngCodec
    {
        static readonly byte[] Signature = { 137, 80, 78, 71, 13, 10, 26, 10 };

        public static bool IsPng(byte[] data)
        {
            if (data == null || data.Length < Signature.Length) return false;
            for (int i = 0; i < Signature.Length; i++)
                if (data[i] != Signature[i]) return false;
            return true;
        }

        /// <summary>The pixels of a PNG file's bytes; <see cref="FormatException"/> for what it cannot read.</summary>
        public static RgbaImage Decode(byte[] data)
        {
            if (!IsPng(data)) throw new FormatException("not a PNG file");
            int pos = Signature.Length;
            int width = 0, height = 0, bitDepth = 0, colorType = -1, interlace = 0;
            byte[] palette = null, transparency = null;
            var idat = new MemoryStream();
            bool ended = false;
            while (!ended)
            {
                if (pos + 8 > data.Length) throw new FormatException("the PNG file is cut short");
                int length = ReadInt(data, pos);
                string type = Encoding.ASCII.GetString(data, pos + 4, 4);
                if (length < 0 || pos + 12 + (long)length > data.Length) throw new FormatException("the PNG file is cut short");
                int body = pos + 8;
                if (Crc(data, pos + 4, length + 4) != (uint)ReadInt(data, body + length)) throw new FormatException($"the PNG chunk {type} is damaged (CRC)");
                switch (type)
                {
                    case "IHDR":
                        width = ReadInt(data, body);
                        height = ReadInt(data, body + 4);
                        bitDepth = data[body + 8];
                        colorType = data[body + 9];
                        interlace = data[body + 12];
                        break;
                    case "PLTE":
                        palette = new byte[length];
                        Buffer.BlockCopy(data, body, palette, 0, length);
                        break;
                    case "tRNS":
                        transparency = new byte[length];
                        Buffer.BlockCopy(data, body, transparency, 0, length);
                        break;
                    case "IDAT":
                        idat.Write(data, body, length);
                        break;
                    case "IEND":
                        ended = true;
                        break;
                }
                pos = body + length + 4;
            }
            if (width < 1 || height < 1 || width > 16384 || height > 16384) throw new FormatException($"unsupported PNG size {width} x {height}");
            if (interlace != 0) throw new FormatException("interlaced PNGs are not supported");
            int channels;
            switch (colorType)
            {
                case 0: channels = 1; break;
                case 2: channels = 3; break;
                case 3: channels = 1; break;
                case 4: channels = 2; break;
                case 6: channels = 4; break;
                default: throw new FormatException($"unsupported PNG color type {colorType}");
            }
            bool indexed = colorType == 3;
            if (indexed ? bitDepth != 1 && bitDepth != 2 && bitDepth != 4 && bitDepth != 8 : bitDepth != 8)
                throw new FormatException($"unsupported PNG bit depth {bitDepth} for color type {colorType}");
            if (indexed && palette == null) throw new FormatException("a palette PNG without a palette");

            int bitsPerPixel = channels * bitDepth;
            int stride = (width * bitsPerPixel + 7) / 8;
            int bpp = Math.Max(1, bitsPerPixel / 8);
            byte[] raw = Inflate(idat.ToArray(), (stride + 1) * height);
            var rows = new byte[stride * height];
            var prev = new byte[stride];
            var cur = new byte[stride];
            for (int y = 0; y < height; y++)
            {
                int filter = raw[y * (stride + 1)];
                Buffer.BlockCopy(raw, y * (stride + 1) + 1, cur, 0, stride);
                Unfilter(filter, cur, prev, bpp);
                Buffer.BlockCopy(cur, 0, rows, y * stride, stride);
                byte[] t = prev;
                prev = cur;
                cur = t;
            }

            var rgba = new byte[width * height * 4];
            for (int y = 0; y < height; y++)
            {
                int row = y * stride;
                for (int x = 0; x < width; x++)
                {
                    int o = (y * width + x) * 4;
                    switch (colorType)
                    {
                        case 0:
                        {
                            byte g = rows[row + x];
                            rgba[o] = rgba[o + 1] = rgba[o + 2] = g;
                            rgba[o + 3] = transparency != null && transparency.Length >= 2 && ReadShort(transparency, 0) == g ? (byte)0 : (byte)255;
                            break;
                        }
                        case 2:
                        {
                            int p = row + x * 3;
                            rgba[o] = rows[p];
                            rgba[o + 1] = rows[p + 1];
                            rgba[o + 2] = rows[p + 2];
                            bool clear = transparency != null && transparency.Length >= 6 && ReadShort(transparency, 0) == rows[p] &&
                                         ReadShort(transparency, 2) == rows[p + 1] && ReadShort(transparency, 4) == rows[p + 2];
                            rgba[o + 3] = clear ? (byte)0 : (byte)255;
                            break;
                        }
                        case 3:
                        {
                            int bit = x * bitDepth;
                            int index = (rows[row + bit / 8] >> (8 - bitDepth - bit % 8)) & ((1 << bitDepth) - 1);
                            if (index * 3 + 2 >= palette.Length) throw new FormatException($"palette index {index} outside the palette");
                            rgba[o] = palette[index * 3];
                            rgba[o + 1] = palette[index * 3 + 1];
                            rgba[o + 2] = palette[index * 3 + 2];
                            rgba[o + 3] = transparency != null && index < transparency.Length ? transparency[index] : (byte)255;
                            break;
                        }
                        case 4:
                        {
                            int p = row + x * 2;
                            rgba[o] = rgba[o + 1] = rgba[o + 2] = rows[p];
                            rgba[o + 3] = rows[p + 1];
                            break;
                        }
                        default:
                            Buffer.BlockCopy(rows, row + x * 4, rgba, o, 4);
                            break;
                    }
                }
            }
            return new RgbaImage(width, height, rgba);
        }

        /// <summary>An 8-bit RGBA PNG of the image (no gamma, no color profile, no other chunks).</summary>
        public static byte[] Encode(RgbaImage image)
        {
            if (image == null) throw new ArgumentNullException(nameof(image));
            int stride = image.Width * 4;
            var raw = new byte[(stride + 1) * image.Height];
            for (int y = 0; y < image.Height; y++)
            {
                // Filter "Sub" per row: far smaller files for flat-colored pictures than none.
                int o = y * (stride + 1);
                raw[o] = 1;
                for (int i = 0; i < stride; i++)
                {
                    int left = i >= 4 ? image.Rgba[y * stride + i - 4] : 0;
                    raw[o + 1 + i] = (byte)(image.Rgba[y * stride + i] - left);
                }
            }
            var file = new MemoryStream();
            file.Write(Signature, 0, Signature.Length);
            var header = new byte[13];
            WriteInt(header, 0, image.Width);
            WriteInt(header, 4, image.Height);
            header[8] = 8;
            header[9] = 6;
            WriteChunk(file, "IHDR", header);
            WriteChunk(file, "IDAT", Deflate(raw));
            WriteChunk(file, "IEND", new byte[0]);
            return file.ToArray();
        }

        static void Unfilter(int filter, byte[] cur, byte[] prev, int bpp)
        {
            switch (filter)
            {
                case 0:
                    return;
                case 1:
                    for (int i = bpp; i < cur.Length; i++) cur[i] = (byte)(cur[i] + cur[i - bpp]);
                    return;
                case 2:
                    for (int i = 0; i < cur.Length; i++) cur[i] = (byte)(cur[i] + prev[i]);
                    return;
                case 3:
                    for (int i = 0; i < cur.Length; i++) cur[i] = (byte)(cur[i] + (((i >= bpp ? cur[i - bpp] : 0) + prev[i]) >> 1));
                    return;
                case 4:
                    for (int i = 0; i < cur.Length; i++)
                    {
                        int a = i >= bpp ? cur[i - bpp] : 0, b = prev[i], c = i >= bpp ? prev[i - bpp] : 0;
                        int p = a + b - c, pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
                        cur[i] = (byte)(cur[i] + (pa <= pb && pa <= pc ? a : pb <= pc ? b : c));
                    }
                    return;
                default:
                    throw new FormatException($"unknown PNG row filter {filter}");
            }
        }

        static byte[] Inflate(byte[] zlib, int expected)
        {
            if (zlib.Length < 6 || (zlib[0] & 0x0f) != 8 || ((zlib[0] << 8) | zlib[1]) % 31 != 0) throw new FormatException("the PNG image data is not zlib data");
            var output = new byte[expected];
            int read = 0;
            try
            {
                using (var inflater = new DeflateStream(new MemoryStream(zlib, 2, zlib.Length - 2), CompressionMode.Decompress))
                {
                    int n;
                    while (read < expected && (n = inflater.Read(output, read, expected - read)) > 0) read += n;
                }
            }
            catch (InvalidDataException e)
            {
                throw new FormatException("the PNG image data is damaged: " + e.Message);
            }
            if (read != expected) throw new FormatException("the PNG image data is cut short");
            return output;
        }

        static byte[] Deflate(byte[] data)
        {
            var output = new MemoryStream();
            output.WriteByte(0x78);
            output.WriteByte(0xda);
            using (var deflater = new DeflateStream(output, CompressionLevel.Optimal, leaveOpen: true))
                deflater.Write(data, 0, data.Length);
            uint a = 1, b = 0;
            foreach (byte x in data)
            {
                a = (a + x) % 65521;
                b = (b + a) % 65521;
            }
            var adler = new byte[4];
            WriteInt(adler, 0, (int)((b << 16) | a));
            output.Write(adler, 0, 4);
            return output.ToArray();
        }

        static void WriteChunk(Stream file, string type, byte[] body)
        {
            var head = new byte[8];
            WriteInt(head, 0, body.Length);
            Encoding.ASCII.GetBytes(type, 0, 4, head, 4);
            file.Write(head, 0, 8);
            file.Write(body, 0, body.Length);
            var both = new byte[4 + body.Length];
            Buffer.BlockCopy(head, 4, both, 0, 4);
            Buffer.BlockCopy(body, 0, both, 4, body.Length);
            var crc = new byte[4];
            WriteInt(crc, 0, (int)Crc(both, 0, both.Length));
            file.Write(crc, 0, 4);
        }

        static uint[] crcTable;

        static uint Crc(byte[] data, int offset, int count)
        {
            if (crcTable == null)
            {
                var table = new uint[256];
                for (uint n = 0; n < 256; n++)
                {
                    uint c = n;
                    for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xedb88320u ^ (c >> 1) : c >> 1;
                    table[n] = c;
                }
                crcTable = table;
            }
            uint crc = 0xffffffffu;
            for (int i = offset; i < offset + count; i++) crc = crcTable[(crc ^ data[i]) & 0xff] ^ (crc >> 8);
            return crc ^ 0xffffffffu;
        }

        static int ReadInt(byte[] d, int p) => (d[p] << 24) | (d[p + 1] << 16) | (d[p + 2] << 8) | d[p + 3];
        static int ReadShort(byte[] d, int p) => (d[p] << 8) | d[p + 1];

        static void WriteInt(byte[] d, int p, int v)
        {
            d[p] = (byte)(v >> 24);
            d[p + 1] = (byte)(v >> 16);
            d[p + 2] = (byte)(v >> 8);
            d[p + 3] = (byte)v;
        }
    }
}
