using UnityEngine.AddressableAssets;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-30-42-289Z-0cbaa9f6", Notes = 0)]
public class GameSceneSO : DescriptionBaseSO
{
	public enum GameSceneType
	{
		Location,
		Menu,
		Initialisation,
		PersistentManagers,
		Gameplay,
		Art
	}

	public GameSceneType sceneType;

	public AssetReference sceneReference;

	public AudioCueSO musicTrack;
}
