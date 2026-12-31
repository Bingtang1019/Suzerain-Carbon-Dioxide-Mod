










using System;
using System.IO;
using System.IO.Pipes;
using System.Reflection;
using System.Text;
using System.Threading;

internal static class Program
{
    private static int _pass, _fail;

    private static void Check(bool ok, string label, string detail = "")
    {
        if (ok) _pass++; else _fail++;
        Console.WriteLine((ok ? "  PASS  " : "  FAIL  ") + label + (detail.Length > 0 ? "   [" + detail + "]" : ""));
    }

    
    
    

    private static void SetLog()
    {
        var f = typeof(Oikonomia.BridgePipe).GetField("_log", BindingFlags.NonPublic | BindingFlags.Static);
        Check(f != null, "装置自检：找到 BridgePipe._log", f == null ? "null" : "ok");
        if (f != null) f.SetValue(null, new BepInEx.Logging.ManualLogSource());
    }

    private static void InvokeServe(NamedPipeServerStream server)
    {
        var mi = typeof(Oikonomia.BridgePipe).GetMethod("Serve", BindingFlags.NonPublic | BindingFlags.Static);
        if (mi == null) throw new InvalidOperationException("BridgePipe.Serve 找不到（签名变了？）");
        mi.Invoke(null, new object[] { server });
    }

    
    
    

    private static int PushChunked(byte[][] chunks, int gapMs)
    {
        string name = "OiPipeTest_" + Guid.NewGuid().ToString("N");
        int ack = -2;
        using (var server = new NamedPipeServerStream(name, PipeDirection.InOut, 1,
                   PipeTransmissionMode.Byte, PipeOptions.None))
        using (var client = new NamedPipeClientStream(".", name, PipeDirection.InOut))
        {
            var connect = new Thread(() => { try { client.Connect(3000); } catch { } });
            connect.IsBackground = true;
            connect.Start();
            server.WaitForConnection();

            var writer = new Thread(() =>
            {
                try
                {
                    for (int i = 0; i < chunks.Length; i++)
                    {
                        if (Verbose) Console.WriteLine("      [cli] write#" + i + " len=" + chunks[i].Length);
                        client.Write(chunks[i], 0, chunks[i].Length);
                        if (Verbose) Console.WriteLine("      [cli] write#" + i + " done");
                        
                        
                        if (i < chunks.Length - 1) Thread.Sleep(gapMs);
                    }
                    if (Verbose) Console.WriteLine("      [cli] all written");
                }
                catch (Exception e) { if (Verbose) Console.WriteLine("      [cli] EX " + e.GetType().Name); }
            });

            
            
            
            var drainer = new Thread(() =>
            {
                try { ack = client.ReadByte(); if (Verbose) Console.WriteLine("      [cli] ack=" + ack); }
                catch { ack = -3; }
            });
            drainer.IsBackground = true;
            writer.IsBackground = true;
            writer.Start();
            drainer.Start();       

            var watchdog = new Thread(() =>
            {
                for (int i = 0; i < 20; i++)
                {
                    Thread.Sleep(500);
                    if (Verbose) Console.WriteLine("      [drv] ...stage=" + Stage + " ack=" + ack);
                }
            });
            watchdog.IsBackground = true;
            if (Verbose) watchdog.Start();

            Thread.Sleep(25);      
            Stage = "invoking Serve";
            if (Verbose) Console.WriteLine("      [drv] connected; invoking Serve ...");
            InvokeServe(server);
            Stage = "serve returned";
            if (Verbose) Console.WriteLine("      [drv] Serve returned; joining ...");
            writer.Join(1500);
            drainer.Join(1500);
            Stage = "joined";
            if (Verbose) Console.WriteLine("      [drv] joined (ack=" + ack + ")");
        }
        return ack;
    }

    private static bool Verbose = false;
    private static volatile string Stage = "init";

    
    
    

    private static byte[] QueryState()
    {
        string name = "OiPipeTest_" + Guid.NewGuid().ToString("N");
        byte[] body = null;
        using (var server = new NamedPipeServerStream(name, PipeDirection.InOut, 1,
                   PipeTransmissionMode.Byte, PipeOptions.None))
        using (var client = new NamedPipeClientStream(".", name, PipeDirection.InOut))
        {
            var connect = new Thread(() => { try { client.Connect(3000); } catch { } });
            connect.IsBackground = true;
            connect.Start();
            server.WaitForConnection();

            var reader = new Thread(() =>
            {
                try
                {
                    client.Write(new byte[] { (byte)'S' }, 0, 1);
                    client.Flush();
                    var len = new byte[4];
                    if (!ReadExact(client, len, 4)) return;
                    int n = BitConverter.ToInt32(len, 0);
                    if (n <= 0 || n > 1 << 20) return;
                    var buf = new byte[n];
                    if (ReadExact(client, buf, n)) body = buf;
                }
                catch { }
            });
            reader.IsBackground = true;
            reader.Start();

            Thread.Sleep(25);
            InvokeServe(server);
            reader.Join(1500);
        }
        return body;
    }

    private static bool ReadExact(Stream s, byte[] buf, int count)
    {
        int got = 0;
        while (got < count)
        {
            int n = s.Read(buf, got, count - got);
            if (n <= 0) return false;
            got += n;
        }
        return true;
    }

    private static string Show(string s)
    {
        if (s == null) return "(null)";
        var sb = new StringBuilder("\"");
        foreach (var c in s)
        {
            if (c == '\uFFFD') sb.Append("<U+FFFD>");
            else if (c == '\uFEFF') sb.Append("<U+FEFF>");
            else sb.Append(c);
        }
        return sb.Append('"').ToString();
    }

    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("═══ BridgePipeTest（分区5 F3/F4 复现装置）═══");

        Verbose = args != null && args.Length > 0 && args[0] == "-v";
        SetLog();

        
        
        try
        {
            Oikonomia.Bridge.Reset();
            PushChunked(new[] { Encoding.UTF8.GetBytes("{\"apiVersion\":2,\"warmup\":true}") }, 0);
            Console.WriteLine("  (预热 done)");
        }
        catch { }

        
        Console.WriteLine("");
        Console.WriteLine("── T3 对照：普通单块推送 ⇒ 应用 + ACK 0x06 ──");
        {
            var p = "{\"apiVersion\":2,\"enabled\":true}";
            Oikonomia.Bridge.Reset();
            int ack = PushChunked(new[] { Encoding.UTF8.GetBytes(p) }, 0);
            Check(ack == 0x06, "T3-a 回了 ACK 0x06", "ack=" + ack);
            Check(Oikonomia.Bridge.LastApplied == p, "T3-b 应用了整段正文",
                "得到 " + Show(Oikonomia.Bridge.LastApplied));
        }

        
        Console.WriteLine("");
        Console.WriteLine("── T1 多字节字符被读块边界切开（旧实现逐块 GetString ⇒ U+FFFD）──");
        {
            var p = "{\"apiVersion\":2,\"enabled\":true,\"note\":\"中文分类\"}";
            byte[] bytes = Encoding.UTF8.GetBytes(p);
            
            int idx = IndexOfUTF8(bytes, Encoding.UTF8.GetBytes("中"));
            int cut = idx + 1;
            var c1 = new byte[cut];
            var c2 = new byte[bytes.Length - cut];
            Array.Copy(bytes, 0, c1, 0, cut);
            Array.Copy(bytes, cut, c2, 0, c2.Length);
            Oikonomia.Bridge.Reset();
            int ack = PushChunked(new[] { c1, c2 }, 100);
            string got = Oikonomia.Bridge.LastApplied;
            bool noReplacement = got != null && got.IndexOf('\uFFFD') < 0;
            Check(ack == 0x06, "T1-a ACK 0x06", "ack=" + ack);
            Check(noReplacement, "T1-b 解码结果无 U+FFFD（整段一次解码）", "得到 " + Show(got));
            Check(got == p, "T1-c 解码结果与原文逐字节相同", "得到 " + Show(got));
        }

        
        Console.WriteLine("");
        Console.WriteLine("── T2 BOM 推送（旧实现 buf[0] != '{' ⇒ 静默丢弃 + 不回 ACK）──");
        {
            var p = "{\"apiVersion\":2,\"enabled\":false}";
            byte[] body = Encoding.UTF8.GetBytes(p);
            var withBom = new byte[3 + body.Length];
            withBom[0] = 0xEF; withBom[1] = 0xBB; withBom[2] = 0xBF;
            Array.Copy(body, 0, withBom, 3, body.Length);
            Oikonomia.Bridge.Reset();
            int ack = PushChunked(new[] { withBom }, 0);
            Check(ack == 0x06, "T2-a 回了 ACK 0x06（旧实现不回）", "ack=" + ack);
            Check(Oikonomia.Bridge.LastApplied == p, "T2-b 应用了去掉 BOM 后的正文",
                "得到 " + Show(Oikonomia.Bridge.LastApplied));
        }

        
        Console.WriteLine("");
        Console.WriteLine("── T2b 前导换行/空格的推送（旧实现同样丢）──");
        {
            var p = "{\"apiVersion\":2,\"enabled\":true}";
            byte[] body = Encoding.UTF8.GetBytes("\r\n  " + p);
            Oikonomia.Bridge.Reset();
            int ack = PushChunked(new[] { body }, 0);
            Check(ack == 0x06, "T2b-a ACK 0x06", "ack=" + ack);
            Check(Oikonomia.Bridge.LastApplied != null
                  && Oikonomia.Bridge.LastApplied.IndexOf(p, StringComparison.Ordinal) >= 0,
                "T2b-b 正文被应用（保留前导空白不影响 JSON 解析）", "得到 " + Show(Oikonomia.Bridge.LastApplied));
        }

        
        Console.WriteLine("");
        Console.WriteLine("── T4 对照：'S' 查 state ⇒ int32 长度 + 正文 ──");
        {
            byte[] body = QueryState();
            string s = body == null ? null : Encoding.UTF8.GetString(body);
            Check(s == "{\"state\":\"stub-state\"}", "T4 状态应答与 stub 一致", "得到 " + Show(s));
        }

        Console.WriteLine("");
        Console.WriteLine("════════════ 结果：PASS=" + _pass + "  FAIL=" + _fail + " ════════════");
        Console.WriteLine("日志行（_log 替身捕获）：");
        foreach (var ln in BepInEx.Logging.ManualLogSource.Lines) Console.WriteLine("    " + ln);
        return _fail == 0 ? 0 : 1;
    }

    private static int IndexOfUTF8(byte[] hay, byte[] needle)
    {
        for (int i = 0; i + needle.Length <= hay.Length; i++)
        {
            bool ok = true;
            for (int j = 0; j < needle.Length; j++) if (hay[i + j] != needle[j]) { ok = false; break; }
            if (ok) return i;
        }
        return -1;
    }
}
