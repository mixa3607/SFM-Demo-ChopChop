using UnityEngine;

/// <summary>Trigger volume on one maze tile that hands its world position and layout variant to the MazeLoadManager when the player enters, then rebuilds the surrounding 3x3 arrangement.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-04-53-262Z-4edf4a89", Notes = 0)]
public class MazeTile : MonoBehaviour
{
	public enum TileDirection
	{
		Center,
		North,
		NorthEast,
		East,
		SouthEast,
		South,
		SouthWest,
		West,
		NorthWest
	}

	public enum Tile
	{
		tile0,
		tile1,
		tile2,
		tile3,
		tile4,
		tile5,
		tile6,
		tile7,
		tile8
	}

	/// <summary>GameObject holding the MazeLoadManager that orchestrates tile placement; queried on player contact.</summary>
	public GameObject mazeManager;

	/// <summary>Compass slot assigned by MazeLoadManager.ArrangeSurroundingTiles relative to the active center tile (Center while this tile is the player's current tile).</summary>
	public TileDirection tileDirectionId;

	/// <summary>Layout variant id (tile0..tile8) matching MazeLoadManager.Tile, used to select the 3x3 surrounding-tile arrangement.</summary>
	public Tile tileId;

	/// <summary>On player entry, reports this tile's position and variant to MazeLoadManager and calls SurroundingTiles to reposition the neighboring tiles.</summary>
	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}
		MazeLoadManager mazeLoadManager = mazeManager.GetComponent<MazeLoadManager>();
		Vector3 position = transform.position;
		mazeLoadManager.posX = position.x;
		MazeLoadManager mazeLoadManager2 = mazeManager.GetComponent<MazeLoadManager>();
		Vector3 position2 = transform.position;
		mazeLoadManager2.posY = position2.y;
		MazeLoadManager mazeLoadManager3 = mazeManager.GetComponent<MazeLoadManager>();
		Vector3 position3 = transform.position;
		mazeLoadManager3.posZ = position3.z;
		if (tileId == Tile.tile0)
		{
			mazeManager.GetComponent<MazeLoadManager>().tileId = MazeLoadManager.Tile.tile0;
			tileDirectionId = TileDirection.Center;
			mazeManager.GetComponent<MazeLoadManager>().SurroundingTiles();
		}
		if (tileId == Tile.tile1)
		{
			mazeManager.GetComponent<MazeLoadManager>().tileId = MazeLoadManager.Tile.tile1;
			tileDirectionId = TileDirection.Center;
			mazeManager.GetComponent<MazeLoadManager>().SurroundingTiles();
		}
		if (tileId == Tile.tile2)
		{
			mazeManager.GetComponent<MazeLoadManager>().tileId = MazeLoadManager.Tile.tile2;
			tileDirectionId = TileDirection.Center;
			mazeManager.GetComponent<MazeLoadManager>().SurroundingTiles();
		}
		if (tileId == Tile.tile3)
		{
			mazeManager.GetComponent<MazeLoadManager>().tileId = MazeLoadManager.Tile.tile3;
			tileDirectionId = TileDirection.Center;
			mazeManager.GetComponent<MazeLoadManager>().SurroundingTiles();
		}
		if (tileId == Tile.tile4)
		{
			mazeManager.GetComponent<MazeLoadManager>().tileId = MazeLoadManager.Tile.tile4;
			tileDirectionId = TileDirection.Center;
			mazeManager.GetComponent<MazeLoadManager>().SurroundingTiles();
		}
		if (tileId == Tile.tile5)
		{
			mazeManager.GetComponent<MazeLoadManager>().tileId = MazeLoadManager.Tile.tile5;
			tileDirectionId = TileDirection.Center;
			mazeManager.GetComponent<MazeLoadManager>().SurroundingTiles();
		}
		if (tileId == Tile.tile6)
		{
			mazeManager.GetComponent<MazeLoadManager>().tileId = MazeLoadManager.Tile.tile6;
			tileDirectionId = TileDirection.Center;
			mazeManager.GetComponent<MazeLoadManager>().SurroundingTiles();
		}
		if (tileId == Tile.tile7)
		{
			mazeManager.GetComponent<MazeLoadManager>().tileId = MazeLoadManager.Tile.tile7;
			tileDirectionId = TileDirection.Center;
			mazeManager.GetComponent<MazeLoadManager>().SurroundingTiles();
		}
		if (tileId == Tile.tile8)
		{
			mazeManager.GetComponent<MazeLoadManager>().tileId = MazeLoadManager.Tile.tile8;
			tileDirectionId = TileDirection.Center;
			mazeManager.GetComponent<MazeLoadManager>().SurroundingTiles();
		}
	}
}
