using System;
using System.IO;
using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>Shared local JSON save helpers for fictional gameplay ledgers.</summary>
    public static class LocalJsonSave
    {
        public static bool TryLoad<T>(string fileName, out T data) where T : class
        {
            data = null;
            string path = GetPath(fileName);
            if (string.IsNullOrEmpty(path))
            {
                LocalSaveDiagnostics.RecordIssue("A save file name was rejected.");
                return false;
            }
            MigrateLegacyDefaultSave(fileName, path);
            if (!File.Exists(path))
            {
                LocalSaveDiagnostics.RecordLoad(false, true);
                return false;
            }

            try
            {
                data = JsonUtility.FromJson<T>(File.ReadAllText(path));
                if (data != null)
                {
                    LocalSaveDiagnostics.RecordLoad(true, false);
                    return true;
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not read local save " + fileName + ": " + exception.Message);
            }

            PreserveInvalidFile(path, fileName);
            LocalSaveDiagnostics.RecordIssue("A local save could not be read. A recovery copy was kept when possible.");
            data = null;
            return false;
        }

        public static bool TrySave(string fileName, object data)
        {
            string path = GetPath(fileName);
            if (string.IsNullOrEmpty(path) || data == null) return false;
            string temporaryPath = path + ".tmp";

            try
            {
                string directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(data, true));
                File.Copy(temporaryPath, path, true);
                File.Delete(temporaryPath);
                LocalSaveDiagnostics.RecordWrite(true);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not write local save " + fileName + ": " + exception.Message);
                LocalSaveDiagnostics.RecordWrite(false);
                try
                {
                    if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
                }
                catch (Exception cleanupException)
                {
                    Debug.LogWarning("Could not clean temporary save " + fileName + ": " + cleanupException.Message);
                }
                return false;
            }
        }

        public static void PreserveUnsupportedVersion(string fileName)
        {
            string path = GetPath(fileName);
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try
            {
                string backupPath = path + ".unsupported-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
                File.Copy(path, backupPath, false);
                LocalSaveDiagnostics.RecordIssue("A save uses an unsupported version. A backup was preserved.");
            }
            catch (Exception exception)
            {
                LocalSaveDiagnostics.RecordIssue("A save uses an unsupported version and its backup could not be created.");
                Debug.LogWarning("Could not preserve unsupported save " + fileName + ": " + exception.Message);
            }
        }

        private static string GetPath(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || Path.GetFileName(fileName) != fileName)
            {
                Debug.LogWarning("Rejected invalid local save filename.");
                return null;
            }
            return Path.Combine(SaveProfileContext.GetProfileDirectory(), fileName);
        }

        private static void MigrateLegacyDefaultSave(string fileName, string profilePath)
        {
            if (SaveProfileContext.ActiveProfileId != SaveProfileContext.DefaultProfileId ||
                File.Exists(profilePath)) return;
            string legacyPath = Path.Combine(Application.persistentDataPath, fileName);
            if (!File.Exists(legacyPath)) return;

            try
            {
                string directory = Path.GetDirectoryName(profilePath);
                if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
                File.Copy(legacyPath, profilePath, false);
                LocalSaveDiagnostics.RecordMigration();
                Debug.Log("Migrated legacy local save into the Default profile: " + fileName);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not migrate legacy save " + fileName + ": " + exception.Message);
                LocalSaveDiagnostics.RecordIssue("A legacy save could not be copied into the Default profile.");
            }
        }

        private static void PreserveInvalidFile(string path, string fileName)
        {
            try
            {
                string backupPath = path + ".invalid-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
                File.Copy(path, backupPath, false);
                Debug.LogWarning("Preserved an unreadable local save copy for inspection: " + fileName);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not preserve unreadable local save " + fileName + ": " + exception.Message);
            }
        }
    }
}