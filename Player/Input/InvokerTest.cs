using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class InvokerTest : InvokerBase
{
    private List<string> inputBuffer;
    private int maxInputNum = 1;
    private ComboTrieNode root;
    [SerializeField]
    private TextAsset comboConfiguration;

    public InvokerTest(RequestReceiverBase receiver, IBeat beat) : base(receiver, beat)
    {
        inputBuffer = new List<string>(maxInputNum);
        root = new ComboTrieNode();
        RegisterRequestCommandCombo();
    }

    public override void InputCommand(string commandKey)
    {
        if (inputBuffer.Count == maxInputNum)
        {
            inputBuffer.RemoveAt(0);
        }

        inputBuffer.Add(commandKey.ToUpper());
    }

    protected override void OnUpdate()
    {
        // if (inputBuffer.Count != 0)
        //     Debug.Log(inputBuffer[0]);
        MatchInputToRequest();
    }

    public int NormalRequestID(int commandID)
    {
        switch (commandID)
        {
            case InputCommandID.Move:
                return RequestID.Move;
            case InputCommandID.Attack:
                return RequestID.Attack;
            case InputCommandID.Jump:
                return RequestID.Jump;
            case InputCommandID.Dash:
                return RequestID.Dash;
            case InputCommandID.Idle:
                return RequestID.Idle;
            default:
                return RequestID.Idle;
        }
    }

    public int SpecialRequestID(int commandID)
    {
        switch (commandID)
        {
            case InputCommandID.Move:
                return RequestID.Move;
            case InputCommandID.Attack:
                return RequestID.specialAttack;
            case InputCommandID.Jump:
                return RequestID.Jump;
            case InputCommandID.Dash:
                return RequestID.specialDash;
            case InputCommandID.Idle:
                return RequestID.Idle;
            default:
                return RequestID.Idle;
        }
    }

    private void MatchInputToRequest()
    {
        int curRequestID = -1;
        var node = root;
        for (int i = inputBuffer.Count - 1; i >= 0; i--)
        {
            var input = inputBuffer[i];
            if (!node.ContainsKey(input))
            {
                continue;
            }
            else
            {
                var valueNode = node.GetValue(input);
                if (valueNode.IsTerminal())
                {
                    curRequestID = valueNode.GetRequestID();
                }
                node = valueNode;
            }
        }

        if (curRequestID != -1)
        {
            m_requestreceiver.RequestReceive(curRequestID);
            inputBuffer.Clear();
            //Debug.Log($"发送请求, 请求ID: {curRequestID}");
        }
    }

    private void RegisterRequestCommandCombo()
    {
        comboConfiguration = Resources.Load<TextAsset>("Input/RequestCommandCombo");
        if (comboConfiguration == null)
        {
            Debug.LogError("技能表不存在！");
        }
        string[] lines = comboConfiguration.ToString().Split('\n');

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(',');

            if (parts.Length < 2) continue;

            if (int.TryParse(parts[0], out int requestId))
            {
                string[] combo = parts[1].Split('+');
                //Debug.Log($"Loaded RequestID: {requestId}, Combo: {string.Join(" + ", combo)}");
                InsertCombo(combo.Reverse().ToArray(), requestId);
            }
        }
    }

    private void InsertCombo(string[] combo, int requestID)
    {
        var node = root;
        foreach (var key in combo)
        {
            string upperKey = key.ToUpper();
            if (!node.ContainsKey(upperKey))
            {
                ComboTrieNode childNode = new ComboTrieNode();
                node.InsertKeyValue(upperKey, childNode);
                node = childNode;
            }
            else
            {
                node = node.GetValue(upperKey);
            }
        }

        node.SetRequestID(requestID);
    }
}

public class InputCommandID
{
    public const int Idle = 0;
    public const int Move = 1;
    public const int Attack = 2;
    public const int Jump = 3;
    public const int Dash = 4;
}



