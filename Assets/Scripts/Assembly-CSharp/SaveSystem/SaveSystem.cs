using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

/// <summary>ScriptableObject that persists inventory, finished questlines, settings, and the last loaded location to save.chop, rotating the previous file to save.chop.bak, driven by save/load event channels.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-28-44-546Z-968753fd", Notes = 0)]
public class SaveSystem : ScriptableObject
{
	[SerializeField]
	private VoidEventChannelSO _saveSettingsEvent;

	[SerializeField]
	private LoadEventChannelSO _loadLocation;

	[SerializeField]
	private InventorySO _playerInventory;

	[SerializeField]
	private SettingsSO _currentSettings;

	[SerializeField]
	private QuestManagerSO _questManagerSO;

	public string saveFilename = "save.chop";

	public string backupSaveFilename = "save.chop.bak";

	public Save saveData = new Save
	{
		_itemStacks = new List<SerializedItemStack>(),
		_finishedQuestlineItemsGUIds = new List<string>()
	};

	private void OnEnable()
	{
		_saveSettingsEvent.OnEventRaised += SaveSettings;
		_loadLocation.OnLoadingRequested += CacheLoadLocations;
	}

	private void OnDisable()
	{
		_saveSettingsEvent.OnEventRaised -= SaveSettings;
		_loadLocation.OnLoadingRequested -= CacheLoadLocations;
	}

	/// <summary>Records the requested LocationSO's GUID before persisting, so loading resumes at the last visited scene.</summary>
	private void CacheLoadLocations(GameSceneSO locationToLoad, bool showLoadingScreen, bool fadeScreen)
	{
		if (locationToLoad is LocationSO locationSO && locationSO != null)
		{
			saveData._locationId = locationSO.Guid;
		}
		SaveDataToDisk();
	}

	/// <summary>Reads save.chop through FileManager and overwrites saveData in place; returns false when the file cannot be read.</summary>
	public bool LoadSaveDataFromDisk()
	{
		if (!FileManager.LoadFromFile(saveFilename, out string result))
		{
			return false;
		}
		saveData.LoadFromJson(result);
		return true;
	}

	/// <summary>Clears the live inventory and repopulates it by addressable-loading each saved item stack's ItemSO.</summary>
	public IEnumerator LoadSavedInventory()
	{
		_playerInventory.Items.Clear();
		foreach (SerializedItemStack serializedItemStack in saveData._itemStacks)
		{
			AsyncOperationHandle<ItemSO> loadItemOperationHandle = Addressables.LoadAssetAsync<ItemSO>(serializedItemStack.itemGuid);
			yield return loadItemOperationHandle;
			if (loadItemOperationHandle.Status == AsyncOperationStatus.Succeeded)
			{
				_playerInventory.Add(loadItemOperationHandle.Result, serializedItemStack.amount);
			}
		}
	}

	public void LoadSavedQuestlineStatus()
	{
		_questManagerSO.SetFinishedQuestlineItemsFromSave(saveData._finishedQuestlineItemsGUIds);
	}

	/// <summary>Snapshots inventory and finished questlines into saveData, rotates the old file to the backup, then writes compact JSON.</summary>
	public void SaveDataToDisk()
	{
		saveData._itemStacks.Clear();
		foreach (ItemStack itemStack in _playerInventory.Items)
		{
			saveData._itemStacks.Add(new SerializedItemStack(itemStack.Item.Guid, itemStack.Amount));
		}
		saveData._finishedQuestlineItemsGUIds.Clear();
		foreach (string finishedQuestlineItemGuid in _questManagerSO.GetFinishedQuestlineItemsGUIds())
		{
			saveData._finishedQuestlineItemsGUIds.Add(finishedQuestlineItemGuid);
		}
		if (FileManager.MoveFile(saveFilename, backupSaveFilename))
		{
			FileManager.WriteToFile(saveFilename, JsonUtility.ToJson(saveData, prettyPrint: false));
		}
	}

	public void WriteEmptySaveFile()
	{
		FileManager.WriteToFile(saveFilename, "");
	}

	/// <summary>Resets inventory and questlines and clears the save file before writing a fresh snapshot.</summary>
	public void SetNewGameData()
	{
		FileManager.WriteToFile(saveFilename, "");
		_playerInventory.Init();
		_questManagerSO.ResetQuestlines();
		SaveDataToDisk();
	}

	/// <summary>Copies the current SettingsSO values into saveData when the save-settings event is raised.</summary>
	private void SaveSettings()
	{
		saveData._masterVolume = _currentSettings.MasterVolume;
		saveData._musicVolume = _currentSettings.MusicVolume;
		saveData._sfxVolume = _currentSettings.SfxVolume;
		saveData._resolutionsIndex = _currentSettings.ResolutionsIndex;
		saveData._antiAliasingIndex = _currentSettings.AntiAliasingIndex;
		saveData._shadowDistance = _currentSettings.ShadowDistance;
		saveData._isFullscreen = _currentSettings.IsFullscreen;
		saveData._currentLocale = _currentSettings.CurrentLocale;
	}
}
