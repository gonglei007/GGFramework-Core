using System;
using System.IO;

namespace GGFramework.Core.SecureStorage.Tests
{
    public static class SecureStorageScenarios
    {
        public static void Run(string root)
        {
            Directory.CreateDirectory(root);
            SecureDirectory Open() => new SecureDirectory(root,"framework.test.keys",_=>new[]{"draft","original"},s=>s=="original");
            string path=Path.Combine(root,"draft");
            string original=Path.Combine(root,"original");
            File.WriteAllText(path,"before");
            File.WriteAllText(original,"source");
            var dir=Open();
            var file=dir.FileAt("draft");
            if (file.Read()!="before" || File.ReadAllText(path).Contains("before")) throw new Exception();
            if (dir.FileAt("original").Read()!="source" || File.ReadAllText(original)!="source") throw new Exception();
            file.Write("before","after");
            if (Open().FileAt("draft").Read()!="after") throw new Exception();
            try { file.Write("before","stale"); throw new Exception(); } catch(IOException) {}
            try { dir.FileAt("../other"); throw new Exception(); } catch(ArgumentException) {}
            File.Copy(path,Path.Combine(root,"other"));
            try { dir.FileAt("other").Read(); throw new Exception(); } catch(IOException) {}
            File.WriteAllText(path,"unsealed");
            try { Open().FileAt("draft").Read(); throw new Exception(); } catch(IOException) {}
        }
    }
#if UNITY_INCLUDE_TESTS && UNITY_EDITOR_WIN
    public sealed class SecureStorageTests
    {
        [NUnit.Framework.Test] public void Contract() =>
            SecureStorageScenarios.Run(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")));
    }
#endif
}
