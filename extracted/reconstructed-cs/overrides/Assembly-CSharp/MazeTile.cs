using UnityEngine;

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

	public GameObject mazeManager;

	public TileDirection tileDirectionId;

	public Tile tileId;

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
