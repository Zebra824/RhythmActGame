using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComboTrieNode
{
    private Dictionary<string, ComboTrieNode> childrens = new();
    private int? requestID = null;
    private bool isTerminal => requestID.HasValue;

    public ComboTrieNode()
    {

    }

    public bool ContainsKey(string key)
    {
        return childrens.ContainsKey(key);
    }

    public void InsertKeyValue(string key, ComboTrieNode node)
    {
        childrens.Add(key, node);
    }

    public bool IsTerminal()
    {
        return isTerminal;
    }

    public int GetRequestID()
    {
        return requestID.HasValue ? requestID.Value : -1;
    }

    public void SetRequestID(int id)
    {
        if (requestID.HasValue)
        {
            return;
        }

        requestID = id;
    }

    public ComboTrieNode GetValue(string key)
    {
        return childrens.TryGetValue(key, out var value) ? value : null;
    }
}
