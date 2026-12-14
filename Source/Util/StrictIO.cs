using System;
using System.IO;

namespace HornetInHallownest.Util;

// File.Exists and Directory.Exists return false on any error (e.g. access denied), hiding why a present path can't be read.
internal static class StrictIO {
    internal static bool Exists(string path) {
        try {
            File.GetAttributes(path);
            return true;
        } catch (Exception e) when (IsNotFound(e)) {
            return false;
        }
    }

    internal static string? ReadAllTextOrNull(string path) {
        try {
            return File.ReadAllText(path);
        } catch (Exception e) when (IsNotFound(e)) {
            return null;
        }
    }

    private static bool IsNotFound(Exception e) => e is FileNotFoundException or DirectoryNotFoundException;
}
