using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.IO;

namespace LibraryApp.Utilities
{
    public class clsUtil
    {
        const string _DirectoryPath = @"C:\LibraryApp";
        public static string ComputeSHA256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
        public static bool CreateDirectory()
        {
            if(Directory.Exists(_DirectoryPath))
            {
                return true;
            }
            else
            {
                try
                {
                    Directory.CreateDirectory(_DirectoryPath);
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error creating directory: " + ex.Message);
                    return false;
                }
            }
        }
        public static string GenerateGUID()
        {
            Guid guid = Guid.NewGuid();
            return guid.ToString();
        }
        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            string fileExtension = Path.GetExtension(sourceFile);
            return GenerateGUID() + fileExtension;
        }
        public static bool HandleFileSaving(ref string sourcePath)
        {
            string newPath = Path.Combine(_DirectoryPath, ReplaceFileNameWithGUID(sourcePath));
            if (!CreateDirectory())
            {
                return false;
            }
            if (!File.Exists(newPath))
            {
                try{
                    File.Copy(sourcePath, newPath);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error copying file: " + ex.Message);
                    return false;
                }
            }
            sourcePath = newPath;
            return true;
        }
    }
}
