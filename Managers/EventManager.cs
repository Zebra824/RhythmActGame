using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : SingletonBase<EventManager>
{
    private readonly Dictionary<EventType, Dictionary<Type, Delegate>> eventDict = new();

    private EventManager()
    {
    }

    public void AddListener(EventType eventType, Action action)
    {
        AddListenerHelper(eventType, typeof(Action), action);
    }

    public void AddListener<T>(EventType eventType, Action<T> action)
    {
        AddListenerHelper(eventType, typeof(Action<T>), action);
    }
    
    public void AddListener<T1, T2>(EventType eventType, Action<T1, T2> action)
    {
        AddListenerHelper(eventType, typeof(Action<T1, T2>), action);
    }

    public void RemoveListener(EventType eventType, Action action)
    {
        RemoveListenerHelper(eventType, typeof(Action), action);
    }

    public void RemoveListener<T>(EventType eventType, Action<T> action)
    {
        RemoveListenerHelper(eventType, typeof(Action<T>), action);
    }
    
    public void RemoveListener<T1, T2>(EventType eventType, Action<T1, T2> action)
    {
        RemoveListenerHelper(eventType, typeof(Action<T1, T2>), action);
    }

    public void Invoke(EventType eventType)
    {
        if (eventDict.TryGetValue(eventType, out var typeDict) &&
            typeDict.TryGetValue(typeof(Action), out var del) &&
            del is Action action)
        {
            action.Invoke();
        }
    }

    public void Invoke<T>(EventType eventType, T arg)
    {
        if (eventDict.TryGetValue(eventType, out var typeDict) &&
            typeDict.TryGetValue(typeof(Action<T>), out var del) &&
            del is Action<T> action)
        {
            action.Invoke(arg);
        }
    }
    
    public void Invoke<T1, T2>(EventType eventType, T1 arg1, T2 arg2)
    {
        if (eventDict.TryGetValue(eventType, out var typeDict) &&
            typeDict.TryGetValue(typeof(Action<T1, T2>), out var del) &&
            del is Action<T1, T2> action)
        {
            action.Invoke(arg1, arg2);
        }
    }
    
    private void AddListenerHelper(EventType eventType, Type type, Delegate del)
    {
        if (eventDict.TryGetValue(eventType, out var typeDict))
        {
            if (typeDict.TryGetValue(type, out var existing))
            {
                typeDict[type] = Delegate.Combine(existing, del);
            }
            else
            {
                typeDict.Add(type, del);
            }
        }
        else
        {
            eventDict.Add(eventType, new Dictionary<Type, Delegate> { { type, del } });
        }
    }

    private void RemoveListenerHelper(EventType eventType, Type type, Delegate del)
    {
        if (!eventDict.TryGetValue(eventType, out var typeDict))
            return;

        if (!typeDict.TryGetValue(type, out var existing))
            return;

        typeDict[type] = Delegate.Remove(existing, del);
    }
}

public enum EventType
{
    MusicStart,
    BeatStart,
    MusicPhase1To2,
    StartFight1,
    StartFight2,
    StartFight3,
    SecondFight,
    NormalAttack,
    TripleAttack,
    QuadraAttack,
    TP,
    Phase2Part2,
    Phase2Part3,
    PlayerHPChange,
    BossInitialization,
    BossHPChange,
    dash,
    BossToughnessChange,
    CameraShakeTest,
    PlayerAttack,
    UIChooseLevel,
    ReadyBeat,
    FastAttack1,
    FastAttack3
}
