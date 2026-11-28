using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SheriffAmericanLife
{
    [Serializable]
    public sealed class SaveProfileMetadata
    {
        public string profileId;
        public string displayName;
        public string createdAt;
    }

    /// <summary>Resolves the active local save-profile folder. The default profile preserves legacy saves.</summary>
    public static class SaveProfileContext
    {
        private const string ActiveProfilePreference = "SheriffAmericanLife.ActiveSaveProfile";
        public const string DefaultProfileId = "default";

        public static string ActiveProfileId
        {
            get
            {
                string id = PlayerPrefs.GetString(ActiveProfilePreference, DefaultProfileId);
                return IsSafeProfileId(id) ? id : DefaultProfileId;
            }
        }

        public static string GetProfileDirectory()
        {
            return Path.Combine(Application.persistentDataPath, "Profiles", ActiveProfileId);
        }

        public static bool IsSafeProfileId(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Length > 48) return false;
            foreach (char character in id)
                if (!(char.IsLetterOrDigit(character) || character == '-' || character == '_'))
                    return false;
            return true;
        }

        public static void SetActiveProfile(string profileId)
        {
            if (!IsSafeProfileId(profileId)) throw new ArgumentException("Invalid save profile ID.");
            PlayerPrefs.SetString(ActiveProfilePreference, profileId);
            PlayerPrefs.Save();
        }
    }

    /// <summary>Local save-profile catalog and clean-new-game entry point. It never deletes existing profiles.</summary>
    public sealed class SaveProfileManager : MonoBehaviour
    {
        [Serializable]
        private sealed class Catalog
        {
            public int version = 1;
            public List<SaveProfileMetadata> profiles = new List<SaveProfileMetadata>();
        }

        private const int CatalogVersion = 1;
        private const int MaximumProfiles = 10;
        private const string CatalogFileName = "save-profiles.json";
        private readonly List<SaveProfileMetadata> profiles = new List<SaveProfileMetadata>();

        public IReadOnlyList<SaveProfileMetadata> Profiles => profiles;
        public string ActiveProfileId => SaveProfileContext.ActiveProfileId;

        private string CatalogPath => Path.Combine(Application.persistentDataPath, CatalogFileName);

        private void Awake()
        {
            LoadCatalog();
            EnsureDefaultProfile();
        }

        public bool SelectProfile(string profileId)
        {
            if (!profiles.Exists(item => item != null && item.profileId == profileId)) return false;
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.buildIndex < 0)
            {
                Debug.LogWarning("Cannot switch save profiles because the active scene is not in Build Settings.");
                return false;
            }
            SaveProfileContext.SetActiveProfile(profileId);
            SceneManager.LoadScene(activeScene.buildIndex);
            return true;
        }

        public SaveProfileMetadata CreateNewGameProfile(string displayName)
        {
            if (profiles.Count >= MaximumProfiles)
            {
                Debug.LogWarning("Save profile limit reached. Existing profiles were left untouched.");
                return null;
            }

            string safeName = string.IsNullOrWhiteSpace(displayName)
                ? "New Game"
                : displayName.Trim();
            if (safeName.Length > 32) safeName = safeName.Substring(0, 32);

            var profile = new SaveProfileMetadata
            {
                profileId = "slot-" + Guid.NewGuid().ToString("N").Substring(0, 12),
                displayName = safeName,
                createdAt = DateTime.UtcNow.ToString("o")
            };
            profiles.Add(profile);
            if (!SaveCatalog())
            {
                profiles.Remove(profile);
                return null;
            }

            return profile;
        }

        public SaveProfileMetadata StartNewGame(string displayName)
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.buildIndex < 0)
            {
                Debug.LogWarning("Cannot start a new save profile because the active scene is not in Build Settings.");
                return null;
            }

            SaveProfileMetadata profile = CreateNewGameProfile(displayName);
            if (profile == null) return null;
            SaveProfileContext.SetActiveProfile(profile.profileId);
            SceneManager.LoadScene(activeScene.buildIndex);
            return profile;
        }

        private void LoadCatalog()
        {
            try
            {
                if (!File.Exists(CatalogPath)) return;
                Catalog catalog = JsonUtility.FromJson<Catalog>(File.ReadAllText(CatalogPath));
                if (catalog == null || catalog.version != CatalogVersion || catalog.profiles == null)
                {
                    PreserveInvalidCatalog();
                    Debug.LogWarning("Save profile catalog has an unsupported format; existing save folders were left untouched.");
                    return;
                }
                profiles.Clear();
                foreach (SaveProfileMetadata profile in catalog.profiles)
                    if (profile != null && SaveProfileContext.IsSafeProfileId(profile.profileId))
                        profiles.Add(profile);
            }
            catch (Exception exception)
            {
                PreserveInvalidCatalog();
                Debug.LogWarning("Could not load save profile catalog; existing save folders were left untouched. " + exception.Message);
            }
        }

        private void EnsureDefaultProfile()
        {
            if (profiles.Exists(item => item != null && item.profileId == SaveProfileContext.DefaultProfileId))
                return;
            profiles.Insert(0, new SaveProfileMetadata
            {
                profileId = SaveProfileContext.DefaultProfileId,
                displayName = "Default",
                createdAt = DateTime.UtcNow.ToString("o")
            });
            SaveCatalog();
        }

        private void PreserveInvalidCatalog()
        {
            try
            {
                if (!File.Exists(CatalogPath)) return;
                string backupPath = CatalogPath + ".invalid-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
                File.Copy(CatalogPath, backupPath, false);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not preserve invalid profile catalog: " + exception.Message);
            }
        }

        private bool SaveCatalog()
        {
            string temporaryPath = CatalogPath + ".tmp";
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(
                    new Catalog { profiles = profiles }, true));
                File.Copy(temporaryPath, CatalogPath, true);
                File.Delete(temporaryPath);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not save profile catalog: " + exception.Message);
                try { if (File.Exists(temporaryPath)) File.Delete(temporaryPath); }
                catch (Exception cleanupException) { Debug.LogWarning(cleanupException.Message); }
                return false;
            }
        }
    }
}