using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public struct CellRef : IEquatable<CellRef>
{
    public int x, z;

    public CellRef(int x, int z)
    {
        this.x = x;
        this.z = z;
    }

    public float Distance(CellRef otherCell)
    {
        int dx = x - otherCell.x;
        int dz = z - otherCell.z;

        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public bool Equals(CellRef otherCell)
    {
        return x == otherCell.x && z == otherCell.z;
    }

    public List<CellRef> GetNeighbors()
    {
        List<CellRef> neighbors = new List<CellRef>();
        List<Vector2Int> directions = new List<Vector2Int>
            {new Vector2Int(1, 0),
             new Vector2Int(1, -1),
             new Vector2Int(0, -1),
             new Vector2Int(-1, -1),
             new Vector2Int(-1, 0),
             new Vector2Int(-1, 1),
             new Vector2Int(0, 1),
             new Vector2Int(1, 1)};

        foreach (Vector2Int direction in directions)
        {
            int newX = x + direction.x;
            int newZ = z + direction.y;
            neighbors.Add(new CellRef(newX, newZ));
        }

        return neighbors;
    }

    public override bool Equals(object obj)
    {
        return obj is CellRef other && Equals(other);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return (x * 397) ^ z;
        }
    }

    public static bool operator ==(CellRef a, CellRef b) => a.Equals(b);
    public static bool operator !=(CellRef a, CellRef b) => !a.Equals(b);

    public static readonly CellRef Invalid = new CellRef(-1, -1);
};

[Flags]
public enum CellData
{
    None = 0,
    Traversable = 1 << 0
};

public class GridMap : MonoBehaviour
{
    [SerializeField]
    private int cellSize;                // size of each square cell
    private int halfCellSize;
    private int xCount;                 
    private int zCount;
    private CellData[,] cellData;
    private Vector3 origin;             // origin of the grid, left bottom corner
    private Bounds mBound;


    // Start is called before the first frame update
    void Start()
    {
        halfCellSize = cellSize / 2;
        InitGrid();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public CellRef GetCellRef(Vector3 position, bool bClamp = false)
    {
        if (bClamp)
        {
            position.x = Mathf.Clamp(position.x, mBound.min.x, mBound.max.x);
            position.z = Mathf.Clamp(position.z, mBound.min.z, mBound.max.z);
        }
        else 
        {
            if (position.x > mBound.max.x || position.x < mBound.min.x || position.z > mBound.max.z || position.z < mBound.min.x)
            {
                Debug.Log("Position is out of bound in GridSystem::GetCellRef()");
                return CellRef.Invalid;
            }
        }

        return new CellRef(Mathf.Clamp(Mathf.FloorToInt(position.x - origin.x / cellSize), 0, xCount - 1),
                           Mathf.Clamp(Mathf.FloorToInt(position.z - origin.z / cellSize), 0, zCount - 1));
    }

    public Vector3 GetCellPosition(CellRef cellRef)
    {
        return new Vector3(origin.x + cellRef.x * cellSize + 0.5f * cellSize, 
                            0, 
                            origin.z + cellRef.z * cellSize + 0.5f * cellSize);
    }

    public bool IsCellValid(CellRef cell)
    {
        return !(cell.x >= xCount
                || cell.x < 0
                || cell.z >= zCount
                || cell.z < 0);
    }

    public bool IsCellTraversable(CellRef cell)
    {
        return (cellData[cell.x, cell.z] & CellData.Traversable) != 0;
    }

    private void InitGrid()
    {
        Renderer renderer = gameObject.GetComponent<Renderer>();
        if (!renderer)
        {
            Debug.Log("Cannot find Renderer in this GameObject in GridSystem::InitGrid()");
        }

        mBound = renderer.bounds;
        xCount = Mathf.FloorToInt(mBound.size.x / cellSize);
        zCount = Mathf.FloorToInt(mBound.size.z / cellSize);
        cellData = new CellData[xCount, zCount];
        origin = new Vector3(mBound.min.x, mBound.min.y + 1.0f, mBound.min.z);

        for (int x = 0; x < xCount; x++)
        {
            for (int y = 0; y < zCount; y++)
            {
                Vector3 cellCenter = origin + new Vector3(x * cellSize + halfCellSize, 0, y * cellSize + halfCellSize);

                bool blocked = Physics.CheckBox(
                    cellCenter,
                    new Vector3(cellSize / 2f, 1f, cellSize / 2f),
                    Quaternion.identity,
                    LayerMask.GetMask("Obstacles")                   
                );

                cellData[x, y] = blocked ? CellData.None : CellData.Traversable;
            }
        }
    }

    public float GetCellSize()
    {
        return cellSize;
    }

    private void OnDrawGizmos()
    {
        if (cellData == null)
            return;

        for (int x = 0; x < xCount; x++)
        {
            for (int y = 0; y < zCount; y++)
            {
                Vector3 cellCenter = origin + new Vector3(x * cellSize + halfCellSize, 0, y * cellSize + halfCellSize);
                Gizmos.color = (cellData[x, y] == CellData.Traversable) ? Color.green : Color.red;
                Gizmos.DrawWireCube(cellCenter, new Vector3(cellSize, 0.1f, cellSize));
            }
        }
    }
}
