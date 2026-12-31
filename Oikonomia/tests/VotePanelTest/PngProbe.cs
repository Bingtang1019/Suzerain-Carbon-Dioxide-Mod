using System;
using System.IO;
using System.IO.Compression;

namespace VotePanelTest
{
    














    internal static class PngProbe
    {
        private static int BeInt(byte[] b, int o)
        {
            return (b[o] << 24) | (b[o + 1] << 16) | (b[o + 2] << 8) | b[o + 3];
        }

        
        internal static byte[,] DecodeAlpha(string path)
        {
            byte[] f = File.ReadAllBytes(path);
            if (f.Length < 8 || f[0] != 0x89 || f[1] != 0x50) throw new Exception("不是 PNG：" + path);
            int pos = 8, w = 0, h = 0, bitDepth = 0, colorType = 0;
            var idat = new MemoryStream();
            while (pos + 8 <= f.Length)
            {
                int len = BeInt(f, pos);
                string type = System.Text.Encoding.ASCII.GetString(f, pos + 4, 4);
                int data = pos + 8;
                if (type == "IHDR")
                {
                    w = BeInt(f, data); h = BeInt(f, data + 4);
                    bitDepth = f[data + 8]; colorType = f[data + 9];
                }
                else if (type == "IDAT") idat.Write(f, data, len);
                else if (type == "IEND") break;
                pos = data + len + 4;
            }
            if (bitDepth != 8) throw new Exception("只支持 8bit PNG（" + bitDepth + "）：" + path);
            int bpp;
            switch (colorType)
            {
                case 6: bpp = 4; break;   
                case 2: bpp = 3; break;   
                case 4: bpp = 2; break;   
                case 0: bpp = 1; break;   
                default: throw new Exception("不支持的颜色类型 " + colorType + "：" + path);
            }
            byte[] raw;
            idat.Position = 0;
            using (var z = new ZLibStream(idat, CompressionMode.Decompress))
            using (var o = new MemoryStream())
            {
                z.CopyTo(o);
                raw = o.ToArray();
            }
            int stride = w * bpp;
            var img = new byte[h, stride];
            int prev = -1, cur = 0;
            for (int y = 0; y < h; y++)
            {
                int filter = raw[cur++];
                for (int x = 0; x < stride; x++)
                {
                    int a = x >= bpp ? img[y, x - bpp] : 0;
                    int b = prev >= 0 ? img[prev, x] : 0;
                    int c = (prev >= 0 && x >= bpp) ? img[prev, x - bpp] : 0;
                    int val = raw[cur++];
                    switch (filter)
                    {
                        case 0: break;
                        case 1: val = (val + a) & 0xFF; break;
                        case 2: val = (val + b) & 0xFF; break;
                        case 3: val = (val + ((a + b) >> 1)) & 0xFF; break;
                        case 4:
                            {
                                int p = a + b - c;
                                int pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
                                int pr = (pa <= pb && pa <= pc) ? a : (pb <= pc ? b : c);
                                val = (val + pr) & 0xFF;
                                break;
                            }
                        default: throw new Exception("未知 PNG 滤波器 " + filter);
                    }
                    img[y, x] = (byte)val;
                }
                prev = y;
            }
            var alpha = new byte[h, w];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    alpha[y, x] = (colorType == 6) ? img[y, x * 4 + 3]
                        : (colorType == 4) ? img[y, x * 2 + 1]
                        : (byte)255;
            return alpha;
        }

        




        internal static bool TrySize(string path, out int w, out int h)
        {
            w = 0; h = 0;
            try
            {
                byte[] f = File.ReadAllBytes(path);
                if (f.Length < 24 || f[0] != 0x89 || f[1] != 0x50) return false;
                w = BeInt(f, 16);
                h = BeInt(f, 20);
                return w > 0 && h > 0;
            }
            catch { return false; }
        }

        
        internal static int RowSpan(byte[,] alpha, int y, byte threshold = 10)
        {
            int w = alpha.GetLength(1);
            int lo = -1, hi = -1;
            for (int x = 0; x < w; x++)
                if (alpha[y, x] > threshold) { if (lo < 0) lo = x; hi = x; }
            return lo < 0 ? 0 : (hi - lo + 1);
        }

        
        internal static void TopBottomSpan(string path, out int top, out int bottom)
        {
            byte[,] a = DecodeAlpha(path);
            int h = a.GetLength(0);
            top = RowSpan(a, 0);
            bottom = RowSpan(a, h - 1);
        }

        




        internal static byte[,,] DecodeRgba(string path)
        {
            byte[] f = File.ReadAllBytes(path);
            if (f.Length < 8 || f[0] != 0x89 || f[1] != 0x50) throw new Exception("不是 PNG：" + path);
            int pos = 8, w = 0, h = 0, bitDepth = 0, colorType = 0;
            var idat = new MemoryStream();
            byte[] plte = null;   
            while (pos + 8 <= f.Length)
            {
                int len = BeInt(f, pos);
                string type = System.Text.Encoding.ASCII.GetString(f, pos + 4, 4);
                int data = pos + 8;
                if (type == "IHDR")
                {
                    w = BeInt(f, data); h = BeInt(f, data + 4);
                    bitDepth = f[data + 8]; colorType = f[data + 9];
                }
                else if (type == "PLTE")
                {
                    plte = new byte[len];
                    Array.Copy(f, data, plte, 0, len);
                }
                else if (type == "IDAT") idat.Write(f, data, len);
                else if (type == "IEND") break;
                pos = data + len + 4;
            }
            if (bitDepth != 8) throw new Exception("只支持 8bit PNG（" + bitDepth + "）：" + path);
            int bpp;
            switch (colorType)
            {
                case 6: bpp = 4; break;
                case 2: bpp = 3; break;
                case 4: bpp = 2; break;
                case 0: bpp = 1; break;
                case 3: bpp = 1; break;   
                default: throw new Exception("不支持的颜色类型 " + colorType + "：" + path);
            }
            byte[] raw;
            idat.Position = 0;
            using (var z = new ZLibStream(idat, CompressionMode.Decompress))
            using (var o = new MemoryStream())
            {
                z.CopyTo(o);
                raw = o.ToArray();
            }
            int stride = w * bpp;
            var img = new byte[h, stride];
            int prev = -1, cur = 0;
            for (int y = 0; y < h; y++)
            {
                int filter = raw[cur++];
                for (int x = 0; x < stride; x++)
                {
                    int a = x >= bpp ? img[y, x - bpp] : 0;
                    int b = prev >= 0 ? img[prev, x] : 0;
                    int c = (prev >= 0 && x >= bpp) ? img[prev, x - bpp] : 0;
                    int val = raw[cur++];
                    switch (filter)
                    {
                        case 0: break;
                        case 1: val = (val + a) & 0xFF; break;
                        case 2: val = (val + b) & 0xFF; break;
                        case 3: val = (val + ((a + b) >> 1)) & 0xFF; break;
                        case 4:
                            {
                                int p = a + b - c;
                                int pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
                                int pr = (pa <= pb && pa <= pc) ? a : (pb <= pc ? b : c);
                                val = (val + pr) & 0xFF;
                                break;
                            }
                        default: throw new Exception("未知 PNG 滤波器 " + filter);
                    }
                    img[y, x] = (byte)val;
                }
                prev = y;
            }
            var rgba = new byte[h, w, 4];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int o = x * bpp;
                    if (colorType == 6) { rgba[y, x, 0] = img[y, o]; rgba[y, x, 1] = img[y, o + 1]; rgba[y, x, 2] = img[y, o + 2]; rgba[y, x, 3] = img[y, o + 3]; }
                    else if (colorType == 2) { rgba[y, x, 0] = img[y, o]; rgba[y, x, 1] = img[y, o + 1]; rgba[y, x, 2] = img[y, o + 2]; rgba[y, x, 3] = 255; }
                    else if (colorType == 4) { rgba[y, x, 0] = img[y, o]; rgba[y, x, 1] = img[y, o]; rgba[y, x, 2] = img[y, o]; rgba[y, x, 3] = img[y, o + 1]; }
                    else if (colorType == 3)
                    {
                        if (plte == null) throw new Exception("索引色 PNG 缺 PLTE：" + path);
                        int k = img[y, o] * 3;
                        if (k + 2 >= plte.Length) throw new Exception("PLTE 下标越界：" + path);
                        rgba[y, x, 0] = plte[k]; rgba[y, x, 1] = plte[k + 1]; rgba[y, x, 2] = plte[k + 2]; rgba[y, x, 3] = 255;
                    }
                    else { rgba[y, x, 0] = img[y, o]; rgba[y, x, 1] = img[y, o]; rgba[y, x, 2] = img[y, o]; rgba[y, x, 3] = 255; }
                }
            return rgba;
        }

        
        internal static void RedBlueMajority(string path, out int red, out int blue)
        {
            byte[,,] p = DecodeRgba(path);
            int h = p.GetLength(0), w = p.GetLength(1);
            red = 0; blue = 0;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (p[y, x, 3] <= 200) continue;
                    int r = p[y, x, 0], b = p[y, x, 2];
                    if (r > b + 5) red++;
                    else if (b > r + 5) blue++;
                }
        }
    }
}
