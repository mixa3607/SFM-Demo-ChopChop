using System;
using System.IO;
using UnityEngine;

/// <summary>Static helper that reads, writes, and atomically backs up save files under Application.persistentDataPath for the SaveSystem.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-17-51-359Z-9d683ed3", Notes = 0)]
public static class FileManager
{
	public static bool WriteToFile(string fileName, string fileContents)
	{
		string path = Path.Combine(Application.persistentDataPath, fileName);
		try
		{
			File.WriteAllText(path, fileContents);
			return true;
		}
		catch (Exception exception)
		{
			Debug.LogError(string.Format("Failed to write to {0} with exception {1}", path, exception));
			return false;
		}
	}

	public static bool LoadFromFile(string fileName, out string result)
	{
		string path = Path.Combine(Application.persistentDataPath, fileName);
		try
		{
			if (!File.Exists(path))
			{
				File.WriteAllText(path, "");
			}
			result = File.ReadAllText(path);
			return true;
		}
		catch (Exception exception)
		{
			Debug.LogError(string.Format("Failed to read from {0} with exception {1}", path, exception));
			result = "";
			return false;
		}
	}

	public static bool MoveFile(string fileName, string newFileName)
	{
		string path = Path.Combine(Application.persistentDataPath, fileName);
		string destinationPath = Path.Combine(Application.persistentDataPath, newFileName);
		try
		{
			if (File.Exists(destinationPath))
			{
				File.Delete(destinationPath);
			}
			if (File.Exists(path))
			{
				File.Move(path, destinationPath);
				return true;
			}
			return false;
		}
		catch (Exception exception)
		{
			Debug.LogError(string.Format("Failed to move file from {0} to {1} with exception {2}", path, destinationPath, exception));
			return false;
		}
	}
}
