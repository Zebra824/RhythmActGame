using System;
using System.Collections.Generic;

public class MinHeap<T>
{
    private List<T> mData;
    private Comparison<T> mComparator;

    public MinHeap(Comparison<T> comparator)
    {
        mData = new List<T>();
        mComparator = comparator;
    }

    public void Push(T item)
    {
        mData.Add(item);
        HeapifyUp(mData.Count-1);
    }

    public T Pop()
    {
        if (mData.Count == 0)
        {
            throw new InvalidOperationException("Heap is empty");
        }
        T top = mData[0];
        mData[0] = mData[mData.Count-1];
        mData.RemoveAt(mData.Count-1);
        HeapifyDown(0);
        return top;
    }

    public T Peek()
    {
        if (mData.Count == 0)
        {
            throw new InvalidOperationException("Heap is empty");
        }
        return mData[0];
    }

    public bool Contains(T element)
    {
        return mData.Contains(element);
    }

    public int Size()
    {
        return mData.Count;
    }

    public bool IsEmpty()
    {
        return mData.Count == 0 ? true : false;
    }

    private void HeapifyUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (mComparator(mData[i], mData[parent]) < 0)
            {
                (mData[i], mData[parent]) = (mData[parent], mData[i]);
                i = parent;
            }
            else 
            {
                break;
            }
        }
    }

    private void HeapifyDown(int i)
    {
        int count = mData.Count;
        while (true)
        {
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            int smallest = i;

            if (left < count && mComparator(mData[left], mData[smallest]) < 0)
            {
                smallest = left;
            }
            if (right < count && mComparator(mData[right], mData[smallest]) < 0)
            {
                smallest = right;
            }
            if (smallest == i)
            {
                break;
            }

            (mData[i], mData[smallest]) = (mData[smallest], mData[i]);
            i = smallest;
        }
    }
}
