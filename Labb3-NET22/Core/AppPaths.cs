using System;
using System.IO;

namespace Labb3_NET22.Core
{
    public static class AppPaths
    {
        public const string AppFolderName = "Labb3NET22";
        public static string Root => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            AppFolderName);
        public static string Ensure() { Directory.CreateDirectory(Root); return Root; }
    }
}