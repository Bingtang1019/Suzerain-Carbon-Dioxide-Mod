using System;
using System.IO;
using System.IO.Pipes;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using BepInEx.Logging;

namespace Oikonomia
{
    






    internal static class BridgePipe
    {
        internal const string PipeName = "OikonomiaBridge";
        const int RequestTimeoutMs = 200;

        private static Thread _thread;
        private static volatile bool _stop;
        private static ManualLogSource _log;

        internal static void Start(ManualLogSource log)
        {
            if (_thread != null) return;
            _log = log;
            _stop = false;
            _thread = new Thread(Loop) { IsBackground = true, Name = "Oikonomia.BridgePipe" };
            _thread.Start();
        }

        internal static void Stop()
        {
            _stop = true;
            try { if (_thread != null) _thread.Join(500); } catch { }
            _thread = null;
        }

        private static void Loop()
        {
            while (!_stop)
            {
                try
                {
                    using (var server = CreateServer())
                    {
                        
                        
                        
                        server.WaitForConnection();
                        Serve(server);
                    }
                }
                catch (Exception e)
                {
                    try { _log?.LogWarning("[OI][pipe] " + e.Message); } catch { }
                    try { Thread.Sleep(5000); } catch { }
                }
            }
        }

        private static NamedPipeServerStream CreateServer()
        {
            
            
            var security = new PipeSecurity();
            security.AddAccessRule(new PipeAccessRule(
                new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null),
                PipeAccessRights.ReadWrite, AccessControlType.Allow));
            return NamedPipeServerStreamAcl.Create(
                PipeName, PipeDirection.InOut, 1, PipeTransmissionMode.Byte,
                PipeOptions.None, 4096, 4096, security,
                HandleInheritability.None, (PipeAccessRights)0);
        }

        private static void Serve(NamedPipeServerStream server)
        {
            try
            {
                var buf = new byte[4096];
                int n = ReadWithTimeout(server, buf, RequestTimeoutMs);
                if (n <= 0) return;

                if (buf[0] == (byte)'S')
                {
                    string json = Bridge.BuildStateForPipe();
                    byte[] body = Encoding.UTF8.GetBytes(json);
                    byte[] len = BitConverter.GetBytes(body.Length);
                    server.Write(len, 0, 4);
                    server.Write(body, 0, body.Length);
                    server.Flush();
                    return;
                }

                
                server.WriteByte(0x06);
                server.Flush();

                
                
                
                
                var all = new MemoryStream();
                all.Write(buf, 0, n);
                int m;
                while ((m = ReadWithTimeout(server, buf, RequestTimeoutMs)) > 0) all.Write(buf, 0, m);
                byte[] body2 = all.ToArray();

                string json2 = StripBom(Encoding.UTF8.GetString(body2, 0, body2.Length));

                string why;
                if (!LooksLikeJsonObject(json2, out why))
                {
                    
                    
                    
                    _log?.LogWarning("[OI][pipe] 收到的推送不是 JSON 对象（" + why + "，字节=" + body2.Length
                        + "）⇒ **未应用**（已回 ACK 0x06；override 状态见 [OI][bridge]）");
                    return;
                }

                
                Bridge.ApplyOverrideJson(json2, Bridge.SourcePipe);
            }
            catch (Exception e)
            {
                try { _log?.LogWarning("[OI][pipe] 处理失败（已忽略）：" + e.Message); } catch { }
            }
        }

        
        internal static string StripBom(string s)
        {
            if (string.IsNullOrEmpty(s)) return s ?? "";
            int i = 0;
            while (i < s.Length && (s[i] == '\uFEFF' || s[i] == '\u200B')) i++;
            return i == 0 ? s : s.Substring(i);
        }

        



        internal static bool LooksLikeJsonObject(string text, out string why)
        {
            why = null;
            if (string.IsNullOrEmpty(text)) { why = "空正文"; return false; }
            int i = 0;
            while (i < text.Length && (text[i] == '\uFEFF' || char.IsWhiteSpace(text[i]))) i++;
            if (i >= text.Length) { why = "只有空白 / BOM"; return false; }
            if (text[i] != '{') { why = "首个非空字符是 '" + text[i] + "'（不是 '{'）"; return false; }
            return true;
        }

        private static int ReadWithTimeout(Stream s, byte[] buf, int timeoutMs)
        {
            int got = -1;
            var t = new Thread(delegate () { try { got = s.Read(buf, 0, buf.Length); } catch { got = -1; } });
            t.IsBackground = true;
            t.Start();
            return t.Join(timeoutMs) ? got : -1;
        }
    }
}
