using UnityEngine;

/// <summary>Repositions the eight surrounding maze tiles around the player's current tile whenever MazeTile reports a player trigger.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class MazeLoadManager : MonoBehaviour
{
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

	public Tile tileId;

	public GameObject[] mazeAreas;

	public float posX;

	public float posY;

	public float posZ;

	/// <summary>World-space spacing between adjacent maze tiles; initialized to 25 units in the constructor.</summary>
	private float tileDistance;

	private Vector3 northPos;

	private Vector3 northEastPos;

	private Vector3 eastPos;

	private Vector3 southEastPos;

	private Vector3 southPos;

	private Vector3 southWestPos;

	private Vector3 westPos;

	private Vector3 northWestPos;

	private void Start()
	{
		SurroundingTiles();
	}

	/// <summary>Maps the current tileId to the permutation of mazeAreas passed to ArrangeSurroundingTiles, rotating the neighbor ring to match the active tile.</summary>
	public void SurroundingTiles()
	{
		if (tileId == Tile.tile0)
		{
			ArrangeSurroundingTiles(mazeAreas[2], mazeAreas[3], mazeAreas[4], mazeAreas[5], mazeAreas[6], mazeAreas[7], mazeAreas[8], mazeAreas[1]);
		}
		if (tileId == Tile.tile1)
		{
			ArrangeSurroundingTiles(mazeAreas[7], mazeAreas[6], mazeAreas[2], mazeAreas[0], mazeAreas[8], mazeAreas[4], mazeAreas[3], mazeAreas[5]);
		}
		if (tileId == Tile.tile2)
		{
			ArrangeSurroundingTiles(mazeAreas[6], mazeAreas[5], mazeAreas[3], mazeAreas[4], mazeAreas[0], mazeAreas[8], mazeAreas[1], mazeAreas[7]);
		}
		if (tileId == Tile.tile3)
		{
			ArrangeSurroundingTiles(mazeAreas[5], mazeAreas[7], mazeAreas[1], mazeAreas[8], mazeAreas[4], mazeAreas[0], mazeAreas[2], mazeAreas[6]);
		}
		if (tileId == Tile.tile4)
		{
			ArrangeSurroundingTiles(mazeAreas[3], mazeAreas[1], mazeAreas[8], mazeAreas[7], mazeAreas[5], mazeAreas[6], mazeAreas[0], mazeAreas[2]);
		}
		if (tileId == Tile.tile5)
		{
			ArrangeSurroundingTiles(mazeAreas[4], mazeAreas[8], mazeAreas[7], mazeAreas[1], mazeAreas[3], mazeAreas[2], mazeAreas[6], mazeAreas[0]);
		}
		if (tileId == Tile.tile6)
		{
			ArrangeSurroundingTiles(mazeAreas[0], mazeAreas[4], mazeAreas[5], mazeAreas[3], mazeAreas[2], mazeAreas[1], mazeAreas[7], mazeAreas[8]);
		}
		if (tileId == Tile.tile7)
		{
			ArrangeSurroundingTiles(mazeAreas[8], mazeAreas[0], mazeAreas[6], mazeAreas[2], mazeAreas[1], mazeAreas[3], mazeAreas[5], mazeAreas[4]);
		}
		if (tileId == Tile.tile8)
		{
			ArrangeSurroundingTiles(mazeAreas[1], mazeAreas[2], mazeAreas[0], mazeAreas[6], mazeAreas[7], mazeAreas[5], mazeAreas[4], mazeAreas[3]);
		}
	}

	/// <summary>Places each neighboring maze area at its compass offset from posX/posZ and tags its MazeTile with the matching TileDirection.</summary>
	public void ArrangeSurroundingTiles(GameObject north, GameObject northEast, GameObject east, GameObject southEast, GameObject south, GameObject southWest, GameObject west, GameObject northWest)
	{
		float baseZ = posZ;
		float baseX = posX;
		northPos = new Vector3(baseX, posY, baseZ + tileDistance);
		northEastPos = new Vector3(baseX + tileDistance, posY, baseZ + tileDistance);
		eastPos = new Vector3(baseX + tileDistance, posY, baseZ);
		southEastPos = new Vector3(baseX + tileDistance, posY, baseZ - tileDistance);
		southPos = new Vector3(baseX, posY, baseZ - tileDistance);
		southWestPos = new Vector3(baseX - tileDistance, posY, baseZ - tileDistance);
		westPos = new Vector3(baseX - tileDistance, posY, baseZ);
		northWestPos = new Vector3(baseX - tileDistance, posY, baseZ + tileDistance);

		MazeTile component = north.GetComponent<MazeTile>();
		component.tileDirectionId = MazeTile.TileDirection.North;
		north.transform.position = northPos;

		MazeTile northEastTile = northEast.GetComponent<MazeTile>();
		northEastTile.tileDirectionId = MazeTile.TileDirection.NorthEast;
		northEast.transform.position = northEastPos;

		MazeTile eastTile = east.GetComponent<MazeTile>();
		eastTile.tileDirectionId = MazeTile.TileDirection.East;
		east.transform.position = eastPos;

		MazeTile southEastTile = southEast.GetComponent<MazeTile>();
		southEastTile.tileDirectionId = MazeTile.TileDirection.SouthEast;
		southEast.transform.position = southEastPos;

		MazeTile southTile = south.GetComponent<MazeTile>();
		southTile.tileDirectionId = MazeTile.TileDirection.South;
		south.transform.position = southPos;

		MazeTile southWestTile = southWest.GetComponent<MazeTile>();
		southWestTile.tileDirectionId = MazeTile.TileDirection.SouthWest;
		southWest.transform.position = southWestPos;

		MazeTile westTile = west.GetComponent<MazeTile>();
		westTile.tileDirectionId = MazeTile.TileDirection.West;
		west.transform.position = westPos;

		MazeTile northWestTile = northWest.GetComponent<MazeTile>();
		northWestTile.tileDirectionId = MazeTile.TileDirection.NorthWest;
		northWest.transform.position = northWestPos;
	}

	public MazeLoadManager()
	{
		mazeAreas = new GameObject[9];
		tileDistance = 25f;
	}
}
