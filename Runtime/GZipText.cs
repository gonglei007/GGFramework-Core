using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace GGFramework.Core
{
    /// <summary>Encodes UTF-8 text in the GZip format used by legacy network responses.</summary>
    public static class GZipText
    {
        public static byte[] Compress(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            if (bytes.Length == 0)
            {
                // Some Unity runtimes omit the GZip member when no bytes are written.
                return new byte[] { 31, 139, 8, 0, 0, 0, 0, 0, 0, 255, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            }

            using (var output = new MemoryStream())
            {
                using (var gzip = new GZipStream(output, CompressionMode.Compress, true))
                {
                    gzip.Write(bytes, 0, bytes.Length);
                }

                return output.ToArray();
            }
        }

        public static string Decompress(byte[] payload)
        {
            using (var input = new MemoryStream(payload))
            using (var gzip = new GZipStream(input, CompressionMode.Decompress))
            using (var output = new MemoryStream())
            {
                gzip.CopyTo(output);
                return Encoding.UTF8.GetString(output.ToArray());
            }
        }

        public static string DecompressBase64(string payload)
        {
            return Decompress(Convert.FromBase64String(payload));
        }
    }
}
