using System.Reflection;

namespace Helpers
{
    public static class ResourceHelper
    {
        public static Stream? GetResourceStream(this string name, Assembly? assembly = null)
        {
            string? fileName = null;
            if (assembly != null)
            {
                fileName = name.FindResource(assembly);
            }            
            if (fileName == null)
            {
                assembly = Assembly.GetEntryAssembly();
                fileName = name.FindResource(assembly);
            }
            if (fileName == null)
            {
                assembly = Assembly.GetExecutingAssembly();
                fileName = name.FindResource(assembly);
            }
            if (fileName == null)
            {
                assembly = Assembly.GetCallingAssembly();
                fileName = name.FindResource(assembly);
            }
            if (fileName == null || assembly == null)
            {
                return null;
            }

            var stream = assembly.GetManifestResourceStream(fileName);
            stream?.Seek(0, SeekOrigin.Begin);
            return stream;
        }

        private static string? FindResource(this string name, Assembly? asm)
        {
            if (asm == null)
            {
                return null;
            }
            var names = asm.GetManifestResourceNames();
            var fileName = names.FirstOrDefault(x => x.ToLower().Contains(name.ToLower()));
            return fileName;
        }

        public static string? GetStringResource(this string name, Assembly? assembly = null)
        {
            var stream = name.GetResourceStream(assembly);
            if (stream == null)
            {
                return null;
            }

            using (var reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }

        public static byte[]? GetByteResource(this string name, Assembly? assembly = null)
        {
            var img = name.GetResourceStream(assembly);
            if (img == null)
                return null;

            byte[] imgBytes = new byte[img.Length];
            img.Read(imgBytes, 0, imgBytes.Length);
            return imgBytes;
        }
        
        public static byte[]? GetBytes(this Stream? stream)
        {
            if (stream == null || stream.Length == 0)
                return [];
            
            byte[] imgBytes = new byte[stream.Length];
            stream.Read(imgBytes, 0, imgBytes.Length);
            return imgBytes;
        }
    }
}
