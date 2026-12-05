using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GridDirection {
	public Vector2Int Vector { get; private set; }

	private GridDirection(int x, int y) {
		Vector = new Vector2Int(x, y);
	}

	public static implicit operator Vector2Int(GridDirection dir) {
		return dir.Vector;
	}

	public static GridDirection GetDirectionFromV2I(Vector2Int v) {
		return CARDINAL_AND_INTERCARDINAL_DIRECTIONS.DefaultIfEmpty(NONE).FirstOrDefault(dir => dir == v);
	}


	public static readonly GridDirection NONE		= new( 0,  0);
	public static readonly GridDirection NORTH		= new( 0,  1);
	public static readonly GridDirection NORTH_EAST = new( 1,  1);
	public static readonly GridDirection EAST		= new( 1,  0);
	public static readonly GridDirection SOUTH_EAST = new( 1, -1);
	public static readonly GridDirection SOUTH		= new( 0, -1);
	public static readonly GridDirection SOUTH_WEST = new(-1, -1);
	public static readonly GridDirection WEST		= new(-1,  0);
	public static readonly GridDirection NORTH_WEST = new(-1,  1);

	public static readonly List<GridDirection> CARDINAL_DIRECTIONS = new List<GridDirection> { NORTH, EAST, SOUTH, WEST };


	public static readonly List<GridDirection> CARDINAL_AND_INTERCARDINAL_DIRECTIONS = new List<GridDirection>() {
		NORTH,
		NORTH_EAST,
		EAST,
		SOUTH_EAST,
		SOUTH,
		SOUTH_WEST,
		WEST,
		NORTH_WEST
	};

	public static readonly List<GridDirection> ALL_DIRECTIONS = new List<GridDirection>() {
		NONE,
		NORTH,
		NORTH_EAST,
		EAST,
		SOUTH_EAST,
		SOUTH,
		SOUTH_WEST,
		WEST,
		NORTH_WEST
	};
}
