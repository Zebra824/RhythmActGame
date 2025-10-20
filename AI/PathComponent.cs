using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PathState
{
    Active,
    Finished,
    Invalid
}

public class PathComponent
{ 
    private GridMap mGrid;
    private GameObject mAgent;
    private Vector3 mDestination;
    private CellRef mDestinationCell;
    private float mArrivalDistance;
    private float mSpeed;
    private PathState mState;
    private List<Vector3> mSteps;

    public PathComponent(GridMap grid, GameObject agent, float speed)
    {
        mGrid = grid;
        mArrivalDistance = grid.GetCellSize();
        mAgent = agent;
        mSpeed = speed;
        mSteps = new List<Vector3>();
    }

    public PathState SetDestination(Vector3 destination)
    {
        mDestination = destination;
        mState = PathState.Invalid;
        CellRef cell = mGrid.GetCellRef(destination);
        if (mGrid.IsCellValid(cell) && mGrid.IsCellTraversable(cell))
        {
            mDestinationCell = cell;
            RefreshPath();
        }

        return mState;
    }

    private void RefreshPath()
    {
        Vector3 startPoint = mAgent.transform.position;

        if (mGrid.GetCellRef(startPoint) == mDestinationCell)
        {
            mState = PathState.Finished;
            return;
        }
        else
        {
            mSteps.Clear();
            List<Vector3> unsmoothedSteps = new List<Vector3>();
            AStar(startPoint, unsmoothedSteps);

            if (mState == PathState.Active)
            {
                SmoothPath(startPoint, ref unsmoothedSteps);
                mSteps = unsmoothedSteps;
                FollowPath();
            }
        }
    }

    struct CellRecord : IEquatable<CellRecord>
    {
        public CellRef cell;
        public float fScore;

        public CellRecord(CellRef cell)
        {
            this.cell = cell;
            fScore = float.MinValue;
        }

        public bool Equals(CellRecord other)
        {
            return cell == other.cell;
        }

        public override bool Equals(object obj)
        {
            return obj is CellRecord other && Equals(other);
        }

        public override int GetHashCode()
        {
            return cell.GetHashCode();
        }
    }

    public void AStar(Vector3 startPoint, List<Vector3> unsmoothedSteps)
    {
        CellRef startCell = mGrid.GetCellRef(startPoint);
        if (!mGrid.IsCellValid(startCell))
        {
            mState = PathState.Invalid;
            return;
        }

        MinHeap<CellRecord> minHeap = new MinHeap<CellRecord>((a,b) => a.fScore.CompareTo(b.fScore));
        Dictionary<CellRef, CellRecord> closeMap = new Dictionary<CellRef, CellRecord>();
        Dictionary<CellRef, float> GScore = new Dictionary<CellRef, float>();
        Dictionary<CellRef, CellRef> parent = new Dictionary<CellRef, CellRef>();

        CellRecord startCellRecord = new CellRecord(startCell);
        GScore.Add(startCell, 0f);
        startCellRecord.fScore = startCell.Distance(mDestinationCell);
        minHeap.Push(startCellRecord);

        while (!minHeap.IsEmpty())
        {
            CellRecord currentRecord = minHeap.Pop();
            if (currentRecord.cell == mDestinationCell)
            {
                unsmoothedSteps.Add(mDestination);
                CellRef currentCell = currentRecord.cell;
                while (true)
                {
                    if (parent.TryGetValue(currentCell, out CellRef parentCell))
                    {
                        if (parentCell.Equals(startCell))
                        {
                            break;
                        }
                        unsmoothedSteps.Insert(0, mGrid.GetCellPosition(parentCell));
                        currentCell = parentCell;
                    }
                    else
                    {
                        throw new InvalidOperationException($"Fail to find parent of cell({currentCell.x}, {currentCell.z})");
                    }
                }

                mState = PathState.Active;
                return;
            }

            closeMap.Add(currentRecord.cell, currentRecord);
            foreach (CellRef neighbor in currentRecord.cell.GetNeighbors())
            {
                if (!mGrid.IsCellValid(neighbor) || !mGrid.IsCellTraversable(neighbor) || closeMap.ContainsKey(neighbor))
                {
                    continue;
                }
                int dx = Mathf.Abs(currentRecord.cell.x - neighbor.x);
                int dy = Mathf.Abs(currentRecord.cell.z - neighbor.z);
                float distance = (dx > 0 && dy >0) ? mGrid.GetCellSize() * Mathf.Sqrt(2f) : mGrid.GetCellSize();
                float gScore = GScore[currentRecord.cell] + distance;
                CellRecord neighborRecord = new CellRecord(neighbor);
                if (!minHeap.Contains(neighborRecord))
                {
                    parent.Add(neighbor, currentRecord.cell);
                    GScore.Add(neighbor, gScore);
                    neighborRecord.fScore = gScore + neighborRecord.cell.Distance(mDestinationCell);
                    minHeap.Push(neighborRecord);
                }
                else
                {
                    if (gScore < GScore[neighbor])
                    {
                        GScore[neighbor] = gScore;
                        parent[neighbor] = currentRecord.cell;
                    }
                }
            }
        }

        mState = PathState.Invalid;
    }

    public void FollowPath()
    {
        if (mSteps.Count == 0)
        {
            Debug.Log("Your steps is 0!");
            return;
        }

        Vector3 direction = (mSteps[0] - mAgent.transform.position).normalized;
        Vector3 lookDirection = direction;
        lookDirection.y = 0f;
        if (lookDirection != Vector3.zero)
        {
            mAgent.transform.rotation = Quaternion.LookRotation(lookDirection);
        }

        Rigidbody rb = mAgent.GetComponent<Rigidbody>();
        if (rb == null)
        {
            throw new NullReferenceException("This agent does not have RigidBody, cannot move");
        }

        rb.MovePosition(rb.position + direction * mSpeed * Time.fixedDeltaTime);
    }

    private void SmoothPath(Vector3 startPoint, ref List<Vector3> unsmoothedSteps)
    {
        List<Vector3> smoothedSteps = new List<Vector3>();
        CellRef startCell = mGrid.GetCellRef(startPoint);
        CellRef endCell = mGrid.GetCellRef(unsmoothedSteps[unsmoothedSteps.Count - 1]);
        int i = 1;

        while (startCell != endCell)
        {
            for (; i < unsmoothedSteps.Count; i++)
            {
                CellRef currentCell = mGrid.GetCellRef(unsmoothedSteps[i]);
                if (!IsPathClear(startCell, currentCell))
                {
                    Vector3 prevPoint = unsmoothedSteps[i - 1];
                    smoothedSteps.Add(prevPoint);
                    startCell = mGrid.GetCellRef(prevPoint);
                    i++;
                    break;
                }
            }

            if (i >= unsmoothedSteps.Count)
            {
                startCell = endCell;
                smoothedSteps.Add(unsmoothedSteps[unsmoothedSteps.Count - 1]);
            }
        }

        unsmoothedSteps = smoothedSteps;
    }

    private bool IsPathClear(CellRef startCell, CellRef endCell)
    {
        int x1 = startCell.x;
        int y1 = startCell.z;
        int x2 = endCell.x;
        int y2 = endCell.z;

        int xStep = x2 > x1 ? 1 : -1;
        int yStep = y2 > y1 ? 1 : -1;

        int xNext = x2 > x1 ? x1 + 1 : x1;
        int yNext = y2 > y1 ? y1 + 1 : y1;
        int xCurrent = x1;
        int yCurrent = y1;

        float xProgress = Ratio(x1, x2, xNext);
        float yProgress = Ratio(y1, y2, yNext);

        while (xProgress < 1 || yProgress < 1)
        {
            bool moveX = xProgress <= yProgress;
            bool moveY = yProgress <= xProgress;

            if (moveX)
            {
                xCurrent += xStep;
                xNext += xStep;
                xProgress = Ratio(x1, x2, xNext);
            }
            if (moveY)
            {
                yCurrent += yStep;
                yNext += yStep;
                yProgress = Ratio(y1, y2, yNext);
            }

            CellRef currentCell = new CellRef(xCurrent, yCurrent);
            if (!mGrid.IsCellTraversable(currentCell))
            {
                return false;
            }
        }

        return true;
    }

    private float Ratio(int startPoint, int endPoint, int value)
    {
        if (startPoint == endPoint)
        {
            return 1;
        }

        if (Sign(endPoint - startPoint) != Sign(endPoint - value))
        {
            return 1;
        }

        return (float)(value - startPoint) / (endPoint - startPoint);
    }

    private int Sign(int x)
    {
        if (x > 0) return 1;
        if (x < 0) return -1;
        return 0;
    }
}
