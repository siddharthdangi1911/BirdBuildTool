using System.Security.Cryptography;
using System.Text;

namespace BirdBuildTool.Core.Common
{
    public static class HashUtility
    {
        public static string ComputeFileHash(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Logger.Warning($"File not found for hashing: {filePath}");
                return string.Empty;
            }

            using(var md5 = MD5.Create())
            {
                using(var stream = File.OpenRead(filePath))
                {
                    Byte[] hashBytes = md5.ComputeHash(stream);
                    return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                }
            }
        }

        public static string ComputeStringHash(string str)
        {
            if (String.IsNullOrEmpty(str))
            {
                Logger.Warning($"provided string is null or Empty");
                return String.Empty;
            }

            using(var md5 = MD5.Create())
            {
                Byte[] bytes = Encoding.UTF8.GetBytes(str);
                Byte[] hashBytes = md5.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }
    }
}
