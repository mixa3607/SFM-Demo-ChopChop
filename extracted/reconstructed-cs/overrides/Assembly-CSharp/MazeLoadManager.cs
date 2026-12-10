using UnityEngine;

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

	public void ArrangeSurroundingTiles(GameObject north, GameObject northEast, GameObject east, GameObject southEast, GameObject south, GameObject southWest, GameObject west, GameObject northWest)
	{
		float num = posZ;
		float num2 = posX;
		northPos = new Vector3(num2, posY, num + tileDistance);
		northEastPos = new Vector3(num2 + tileDistance, posY, num + tileDistance);
		eastPos = new Vector3(num2 + tileDistance, posY, num);
		southEastPos = new Vector3(num2 + tileDistance, posY, num - tileDistance);
		southPos = new Vector3(num2, posY, num - tileDistance);
		southWestPos = new Vector3(num2 - tileDistance, posY, num - tileDistance);
		westPos = new Vector3(num2 - tileDistance, posY, num);
		northWestPos = new Vector3(num2 - tileDistance, posY, num + tileDistance);

		MazeTile component = north.GetComponent<MazeTile>();
		component.tileDirectionId = MazeTile.TileDirection.North;
		north.transform.position = northPos;

		MazeTile component2 = northEast.GetComponent<MazeTile>();
		component2.tileDirectionId = MazeTile.TileDirection.NorthEast;
		northEast.transform.position = northEastPos;

		MazeTile component3 = east.GetComponent<MazeTile>();
		component3.tileDirectionId = MazeTile.TileDirection.East;
		east.transform.position = eastPos;

		MazeTile component4 = southEast.GetComponent<MazeTile>();
		component4.tileDirectionId = MazeTile.TileDirection.SouthEast;
		southEast.transform.position = southEastPos;

		MazeTile component5 = south.GetComponent<MazeTile>();
		component5.tileDirectionId = MazeTile.TileDirection.South;
		south.transform.position = southPos;

		MazeTile component6 = southWest.GetComponent<MazeTile>();
		component6.tileDirectionId = MazeTile.TileDirection.SouthWest;
		southWest.transform.position = southWestPos;

		MazeTile component7 = west.GetComponent<MazeTile>();
		component7.tileDirectionId = MazeTile.TileDirection.West;
		west.transform.position = westPos;

		MazeTile component8 = northWest.GetComponent<MazeTile>();
		component8.tileDirectionId = MazeTile.TileDirection.NorthWest;
		northWest.transform.position = northWestPos;
	}

	public MazeLoadManager()
	{
		mazeAreas = new GameObject[9];
		tileDistance = 25f;
	}
}
