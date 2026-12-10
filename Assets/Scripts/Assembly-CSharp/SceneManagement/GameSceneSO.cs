using UnityEngine.AddressableAssets;

/// <summary>Addressable scene descriptor consumed by SceneLoader, InitializationLoader and the load event channels; bundles the scene's role, asset reference and ambient music cue.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
public class GameSceneSO : DescriptionBaseSO
{
	public enum GameSceneType
	{
		/// <summary>Explorable gameplay location loaded additively by SceneLoader; LocationSO extends this kind with localized level data.</summary>
		Location,
		/// <summary>UI menu scene such as the main menu requested through LoadEventChannelSO.</summary>
		Menu,
		/// <summary>Boot scene containing InitializationLoader, which loads the managers scene and then the main menu.</summary>
		Initialisation,
		/// <summary>Scene holding manager objects that must stay loaded across location transitions.</summary>
		PersistentManagers,
		/// <summary>Gameplay manager scene that SceneLoader loads before any location and keeps alive during gameplay.</summary>
		Gameplay,
		/// <summary>Art and lighting overlay scene loaded alongside a gameplay scene.</summary>
		Art
	}

	/// <summary>Declares the scene's role so loaders can select the appropriate loading flow.</summary>
	public GameSceneType sceneType;

	/// <summary>Addressable reference used to load and unload the scene additively.</summary>
	public AssetReference sceneReference;

	/// <summary>Ambient music cue that MusicPlayer raises when this scene becomes ready.</summary>
	public AudioCueSO musicTrack;
}
