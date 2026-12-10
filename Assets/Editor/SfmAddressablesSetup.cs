using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using UnityEngine.Localization.Settings;

public static class SfmAddressablesSetup
{
    [Serializable]
    private sealed class ManifestEntry
    {
        public string group;
        public string assetPath;
        public string address;
        public string[] labels;
    }

    [Serializable]
    private sealed class ManifestRoot
    {
        public string localizationSettingsPath;
        public ManifestEntry[] entries;
    }

    [MenuItem("SFM/Apply Addressables Manifest")]
    public static void ApplyManifest()
    {
        var manifestPath = Path.GetFullPath(Path.Combine("Logs", "sfm-addressables-manifest.json"));
        if (!File.Exists(manifestPath))
        {
            Debug.LogError($"[SfmAddressables] Manifest not found at {manifestPath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var manifest = JsonUtility.FromJson<ManifestRoot>(File.ReadAllText(manifestPath));
        if (manifest == null || manifest.entries == null)
        {
            Debug.LogError("[SfmAddressables] Failed to parse manifest JSON.");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
        if (settings == null)
        {
            Debug.LogError("[SfmAddressables] Failed to create/load AddressableAssetSettings.");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        // Use Asset Database (Fast Mode) in Editor PlayMode so scenes/assets load directly without requiring an Addressables build first.
        settings.ActivePlayModeDataBuilderIndex = 0;

        // Register LocalizationSettings first so Unity.Localization's own group hooks initialize before we populate groups.
        bool registeredLoc = false;
        if (!string.IsNullOrEmpty(manifest.localizationSettingsPath))
        {
            var locSettings = AssetDatabase.LoadAssetAtPath<LocalizationSettings>(manifest.localizationSettingsPath);
            if (locSettings != null)
            {
                EditorBuildSettings.AddConfigObject("com.unity.localization.settings", locSettings, true);
                registeredLoc = true;
            }
            else
            {
                Debug.LogWarning($"[SfmAddressables] LocalizationSettings asset not found at '{manifest.localizationSettingsPath}'");
            }
        }

        // Canonicalize Localization group names to match Unity.Localization AddressableGroupRules on case-insensitive NTFS.
        var groupNameMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["localization-locales"] = "Localization-Locales",
            ["localization-assets-shared"] = "Localization-Assets-Shared",
            ["localization-string-tables-english(en)"] = "Localization-String-Tables-English (en)",
            ["localization-string-tables-french(fr)"] = "Localization-String-Tables-French (fr)",
            ["localization-string-tables-italian(it)"] = "Localization-String-Tables-Italian (it)",
        };

        var groups = new Dictionary<string, AddressableAssetGroup>(StringComparer.OrdinalIgnoreCase);
        int added = 0;
        int skipped = 0;
        int labelsApplied = 0;

        foreach (var item in manifest.entries)
        {
            var guid = AssetDatabase.AssetPathToGUID(item.assetPath);
            if (string.IsNullOrEmpty(guid))
            {
                skipped++;
                Debug.LogWarning($"[SfmAddressables] Missing asset GUID for '{item.assetPath}'");
                continue;
            }

            var groupName = groupNameMap.TryGetValue(item.group, out var mapped) ? mapped : item.group;
            if (!groups.TryGetValue(groupName, out var group))
            {
                foreach (var existing in settings.groups)
                {
                    if (existing != null && string.Equals(existing.Name, groupName, StringComparison.OrdinalIgnoreCase))
                    {
                        group = existing;
                        break;
                    }
                }
                if (group == null)
                {
                    group = settings.CreateGroup(
                        groupName,
                        false,
                        false,
                        false,
                        null,
                        typeof(ContentUpdateGroupSchema),
                        typeof(BundledAssetGroupSchema));
                }
                groups[groupName] = group;
            }

            var entry = settings.CreateOrMoveEntry(guid, group, group.ReadOnly, false);
            if (entry == null)
            {
                skipped++;
                continue;
            }

            entry.address = item.address;
            if (item.labels != null)
            {
                foreach (var label in item.labels)
                {
                    if (string.IsNullOrEmpty(label)) continue;
                    settings.AddLabel(label, false);
                    entry.SetLabel(label, true, true, false);
                    labelsApplied++;
                }
            }

            added++;
        }

        foreach (var g in groups.Values)
            EditorUtility.SetDirty(g);
        EditorUtility.SetDirty(settings);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        var localesGroup = groups.TryGetValue("Localization-Locales", out var lg) ? lg.entries.Count : -1;
        Debug.Log($"[SfmAddressables] Applied manifest: groups={groups.Count}, entriesAdded={added}, skipped={skipped}, labelsApplied={labelsApplied}, localesGroupEntries={localesGroup}, localizationRegistered={registeredLoc}");

        if (Application.isBatchMode)
            EditorApplication.Exit(skipped > 0 || !registeredLoc ? 1 : 0);
    }
}
