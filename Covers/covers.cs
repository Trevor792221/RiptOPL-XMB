// The work of "Get covers.bat": downloads PS2 covers by disc ID, makes each one 140 x 200 with 256 colors (what
// RiptOPL shows, at about 20 KB), and puts them all in one ART\art.tar. C# 5, as Windows PowerShell compiles.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

public static class Covers
{
    const string Source = "https://raw.githubusercontent.com/xlenore/ps2-covers/main/covers/default/{0}.jpg";
    const int Width = 140, Height = 200, Workers = 6, Tries = 6;

    static readonly object Lock = new object();
    static Queue<string> todo;
    static HashSet<string> none;
    static string work, noneFile;
    static int done, made, absent, failed, total;
    static string lastError = "";
    static volatile bool stop;

    static bool Is(string id, string prefixes)
    {
        return Array.IndexOf(prefixes.Split(' '), id.Substring(0, 4)) >= 0;
    }

    // Pictures are kept in keep, so a second run goes on where the first ended; the archive goes to folder\ART.
    // region: 1 North America, 2 Europe, 3 the rest, 4 everything. Returns how many did not work.
    public static int Run(string titles, string keep, string folder, int region)
    {
        const string america = "SLUS SCUS", europe = "SLES SCES SLED SCED TLES TCES";
        var ids = new List<string>();
        foreach (string line in File.ReadAllLines(titles)) {
            if (line.Length < 13 || line[11] != ' ')
                continue;
            string id = line.Substring(0, 11);
            if (region == 4 || (region == 1 && Is(id, america)) || (region == 2 && Is(id, europe)) || (region == 3 && !Is(id, america) && !Is(id, europe)))
                ids.Add(id);
        }
        work = keep;
        noneFile = Path.Combine(work, "no-cover.txt");
        Directory.CreateDirectory(work);
        none = new HashSet<string>(File.Exists(noneFile) ? File.ReadAllLines(noneFile) : new string[0]);
        todo = new Queue<string>();
        foreach (string id in ids)
            if (!none.Contains(id) && !File.Exists(Picture(id)))
                todo.Enqueue(id);
        total = todo.Count;
        done = made = absent = failed = 0;
        stop = false;
        Console.WriteLine("{0} games, {1} to look up, {2} done before.", ids.Count, total, ids.Count - total);

        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2, not the default on older Windows
        ServicePointManager.DefaultConnectionLimit = Workers;
        var threads = new List<Thread>();
        for (int i = 0; i < Workers; i++) {
            var t = new Thread(Work);
            t.IsBackground = true;
            t.Start();
            threads.Add(t);
        }
        DateTime start = DateTime.UtcNow;
        while (threads.Exists(delegate(Thread t) { return t.IsAlive; })) {
            Thread.Sleep(500);
            Show(start);
        }
        Show(start);
        Console.WriteLine();
        if (failed > 0)
            Console.WriteLine("{0} did not work (last: {1}). Run this again to get them.", failed, lastError);

        var pictures = new List<string>();
        foreach (string id in ids)
            if (File.Exists(Picture(id)))
                pictures.Add(id);
        if (pictures.Count == 0)
            return Math.Max(failed, 1);
        string art = Path.Combine(folder, "ART");
        Directory.CreateDirectory(art);
        string tar = Path.Combine(art, "art.tar");
        WriteTar(tar + ".new", pictures);
        if (File.Exists(tar))
            File.Delete(tar);
        File.Move(tar + ".new", tar);
        Console.WriteLine("{0} covers in {1} ({2:0} MB)", pictures.Count, tar, new FileInfo(tar).Length / 1048576.0);
        return failed;
    }

    static string Picture(string id)
    {
        return Path.Combine(work, id + "_COV.png");
    }

    static void Show(DateTime start)
    {
        int d = done;
        double minutes = (DateTime.UtcNow - start).TotalMinutes;
        string left = d > 50 && d < total ? string.Format(", about {0:0} min left", Math.Ceiling(minutes * (total - d) / d)) : "";
        Console.Write("\r{0} of {1}: {2} covers, {3} without one{4}          ", d, total, made, absent, left);
    }

    static void Work()
    {
        for (;;) {
            string id;
            lock (Lock) {
                if (todo.Count == 0 || stop)
                    return;
                id = todo.Dequeue();
            }
            string error = null;
            byte[] jpg = null;
            try {
                jpg = Download(string.Format(Source, id.Substring(0, 4) + "-" + id.Substring(5, 3) + id.Substring(9, 2)), out error);
                if (jpg != null) {
                    string path = Picture(id);
                    File.WriteAllBytes(path + ".new", Convert(jpg));
                    File.Move(path + ".new", path);
                }
            } catch (Exception e) {
                error = e.Message;
                jpg = null;
            }
            lock (Lock) {
                done++;
                if (jpg != null)
                    made++;
                else if (error == null) {
                    absent++;
                    File.AppendAllText(noneFile, id + "\r\n");
                } else {
                    failed++;
                    lastError = error;
                    if (failed >= 12 && made + absent == 0)
                        stop = true; // no network, or the site is gone: say so now
                }
            }
        }
    }

    // The file; null with no error when the site has none
    static byte[] Download(string url, out string error)
    {
        error = null;
        for (int i = 1;; i++) {
            int wait = 1000 << i;
            try {
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = "riptopl-covers";
                request.Timeout = request.ReadWriteTimeout = 30000;
                using (var response = request.GetResponse())
                using (var stream = response.GetResponseStream())
                using (var memory = new MemoryStream()) {
                    stream.CopyTo(memory);
                    if (response.ContentLength >= 0 && memory.Length != response.ContentLength)
                        throw new IOException("the download broke off");
                    return memory.ToArray();
                }
            } catch (WebException e) {
                var response = e.Response as HttpWebResponse;
                error = e.Message;
                if (response != null) {
                    int code = (int)response.StatusCode, seconds;
                    string after = response.Headers["Retry-After"];
                    response.Close();
                    if (code == 404) {
                        error = null;
                        return null;
                    }
                    if (code == 429) // asked to slow down
                        wait = after != null && int.TryParse(after, out seconds) ? Math.Min(seconds, 300) * 1000 + 1000 : 30000;
                }
            } catch (IOException e) {
                error = e.Message;
            }
            if (i == Tries || (i == 2 && made + absent == 0)) // nothing worked yet: most likely no network
                return null;
            Thread.Sleep(wait);
        }
    }

    // ---- a picture of any size to a 140 x 200 PNG with a palette ----

    public static byte[] Convert(byte[] picture)
    {
        var bgr = new byte[Width * Height * 4];
        using (var memory = new MemoryStream(picture))
        using (var image = Image.FromStream(memory))
        using (var small = new Bitmap(Width, Height, PixelFormat.Format32bppArgb)) {
            using (var g = Graphics.FromImage(small))
            using (var edge = new ImageAttributes()) {
                g.Clear(Color.Black);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                edge.SetWrapMode(WrapMode.TileFlipXY); // no dark rim
                g.DrawImage(image, new Rectangle(0, 0, Width, Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, edge);
            }
            var bits = small.LockBits(new Rectangle(0, 0, Width, Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            for (int y = 0; y < Height; y++)
                Marshal.Copy(new IntPtr(bits.Scan0.ToInt64() + (long)y * bits.Stride), bgr, y * Width * 4, Width * 4);
            small.UnlockBits(bits);
        }
        byte[] palette = Palette(bgr);
        return Png(palette, Index(bgr, palette));
    }

    // Median cut: the box with the widest spread, times how much of the picture is in it, is halved until there are 256
    static byte[] Palette(byte[] bgr)
    {
        int n = bgr.Length / 4;
        var pixels = new int[n];
        for (int i = 0; i < n; i++)
            pixels[i] = bgr[i * 4 + 2] << 16 | bgr[i * 4 + 1] << 8 | bgr[i * 4];
        var from = new List<int>();
        var count = new List<int>();
        from.Add(0);
        count.Add(n);
        while (from.Count < 256) {
            int best = -1, bestShift = 0;
            double bestScore = 0;
            for (int b = 0; b < from.Count; b++) {
                if (count[b] < 2)
                    continue;
                for (int shift = 0; shift <= 16; shift += 8) {
                    int low = 255, high = 0;
                    for (int i = from[b]; i < from[b] + count[b]; i++) {
                        int v = pixels[i] >> shift & 255;
                        if (v < low)
                            low = v;
                        if (v > high)
                            high = v;
                    }
                    double score = (high - low) * Math.Sqrt(count[b]) * (shift == 8 ? 1.2 : 1.0);
                    if (score > bestScore) {
                        best = b;
                        bestShift = shift;
                        bestScore = score;
                    }
                }
            }
            if (best < 0)
                break; // fewer than 256 colors
            var keys = new int[count[best]];
            for (int i = 0; i < keys.Length; i++)
                keys[i] = pixels[from[best] + i] >> bestShift & 255;
            SortPart(keys, pixels, from[best]);
            int half = keys.Length / 2;
            while (half < keys.Length && half > 0 && keys[half] == keys[half - 1])
                half++;
            if (half == keys.Length)
                for (half = keys.Length / 2; half > 1 && keys[half] == keys[half - 1];)
                    half--;
            from.Add(from[best] + half);
            count.Add(keys.Length - half);
            count[best] = half;
        }
        var palette = new byte[256 * 3];
        for (int b = 0; b < from.Count; b++) {
            long red = 0, green = 0, blue = 0;
            for (int i = from[b]; i < from[b] + count[b]; i++) {
                red += pixels[i] >> 16 & 255;
                green += pixels[i] >> 8 & 255;
                blue += pixels[i] & 255;
            }
            palette[b * 3] = (byte)(red / count[b]);
            palette[b * 3 + 1] = (byte)(green / count[b]);
            palette[b * 3 + 2] = (byte)(blue / count[b]);
        }
        return palette;
    }

    // keys.Length items from offset from on, in the order of their keys
    static void SortPart(int[] keys, int[] items, int from)
    {
        var part = new int[keys.Length];
        Array.Copy(items, from, part, 0, part.Length);
        Array.Sort(keys, part);
        Array.Copy(part, 0, items, from, part.Length);
    }

    // Nearest color, with a part of the error handed to the neighbours (Floyd-Steinberg, at three quarters)
    static byte[] Index(byte[] bgr, byte[] palette)
    {
        var index = new byte[Width * Height];
        var near = new Dictionary<int, byte>();
        var error = new float[2, (Width + 2) * 3];
        for (int y = 0; y < Height; y++) {
            int row = y & 1, next = row ^ 1;
            for (int i = 0; i < (Width + 2) * 3; i++)
                error[next, i] = 0;
            for (int x = 0; x < Width; x++) {
                int at = (y * Width + x) * 4, key = 0;
                var want = new int[3];
                for (int c = 0; c < 3; c++) {
                    want[c] = Math.Max(0, Math.Min(255, (int)Math.Round(bgr[at + 2 - c] + error[row, (x + 1) * 3 + c])));
                    key = key << 8 | want[c];
                }
                byte best;
                if (!near.TryGetValue(key, out best)) {
                    int bestDistance = int.MaxValue;
                    for (int p = 0; p < 256; p++) {
                        int r = want[0] - palette[p * 3], g = want[1] - palette[p * 3 + 1], b = want[2] - palette[p * 3 + 2];
                        int distance = 3 * r * r + 6 * g * g + b * b;
                        if (distance < bestDistance) {
                            bestDistance = distance;
                            best = (byte)p;
                        }
                    }
                    near[key] = best;
                }
                index[y * Width + x] = best;
                for (int c = 0; c < 3; c++) {
                    float e = (want[c] - palette[best * 3 + c]) * 0.75f / 16;
                    error[row, (x + 2) * 3 + c] += e * 7;
                    error[next, x * 3 + c] += e * 3;
                    error[next, (x + 1) * 3 + c] += e * 5;
                    error[next, (x + 2) * 3 + c] += e;
                }
            }
        }
        return index;
    }

    static readonly uint[] CrcTable = MakeCrcTable();
    static uint[] MakeCrcTable()
    {
        var table = new uint[256];
        for (uint i = 0; i < 256; i++) {
            uint c = i;
            for (int k = 0; k < 8; k++)
                c = (c & 1) != 0 ? 0xEDB88320 ^ c >> 1 : c >> 1;
            table[i] = c;
        }
        return table;
    }

    static void Chunk(Stream to, string type, byte[] data)
    {
        var all = new byte[data.Length + 4];
        Encoding.ASCII.GetBytes(type).CopyTo(all, 0);
        data.CopyTo(all, 4);
        uint crc = 0xFFFFFFFF;
        foreach (byte b in all)
            crc = CrcTable[(crc ^ b) & 255] ^ crc >> 8;
        Big(to, (uint)data.Length);
        to.Write(all, 0, all.Length);
        Big(to, ~crc);
    }

    static void Big(Stream to, uint v)
    {
        to.Write(new[] {(byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v}, 0, 4);
    }

    static byte[] Png(byte[] palette, byte[] index)
    {
        var file = new MemoryStream();
        file.Write(new byte[] {0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A}, 0, 8);
        Chunk(file, "IHDR", new byte[] {0, 0, 0, Width, 0, 0, 0, Height, 8, 3, 0, 0, 0});
        Chunk(file, "PLTE", palette);
        var raw = new byte[(Width + 1) * Height]; // each line behind a 0: no filter
        for (int y = 0; y < Height; y++)
            Buffer.BlockCopy(index, y * Width, raw, y * (Width + 1) + 1, Width);
        var data = new MemoryStream();
        data.Write(new byte[] {0x78, 0x9C}, 0, 2);
        using (var deflate = new DeflateStream(data, CompressionMode.Compress, true))
            deflate.Write(raw, 0, raw.Length);
        uint a = 1, s = 0;
        foreach (byte v in raw) {
            a = (a + v) % 65521;
            s = (s + a) % 65521;
        }
        Big(data, s << 16 | a);
        Chunk(file, "IDAT", data.ToArray());
        Chunk(file, "IEND", new byte[0]);
        return file.ToArray();
    }

    // ---- the archive: plain ustar ----

    static void WriteTar(string path, List<string> ids)
    {
        using (var tar = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20)) {
            foreach (string id in ids) {
                byte[] data = File.ReadAllBytes(Picture(id));
                var head = new byte[512];
                Text(head, 0, id + "_COV.png");
                Text(head, 100, "0000644");
                Text(head, 108, "0000000");
                Text(head, 116, "0000000");
                Text(head, 124, System.Convert.ToString(data.Length, 8).PadLeft(11, '0'));
                Text(head, 136, "14000000000");
                Text(head, 148, "        ");
                head[156] = (byte)'0';
                Text(head, 257, "ustar");
                Text(head, 263, "00");
                int sum = 0;
                foreach (byte b in head)
                    sum += b;
                Text(head, 148, System.Convert.ToString(sum, 8).PadLeft(6, '0'));
                head[154] = 0;
                head[155] = (byte)' ';
                tar.Write(head, 0, 512);
                tar.Write(data, 0, data.Length);
                tar.Write(new byte[(512 - data.Length % 512) % 512], 0, (512 - data.Length % 512) % 512);
            }
            tar.Write(new byte[1024], 0, 1024);
        }
    }

    static void Text(byte[] to, int at, string text)
    {
        Encoding.ASCII.GetBytes(text).CopyTo(to, at);
    }
}
