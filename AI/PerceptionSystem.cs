using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PerceptionSystem : MonoBehaviour
{
    private static PerceptionSystem instance;

    [SerializeField]
    private List<PerceptionComponent> perceptionComponents = new();

    [SerializeField]
    private List<TargetComponent> targetComponents = new();

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    public List<PerceptionComponent> GetAllPercetionComponents()
    {
        return perceptionComponents;
    }

    public List<TargetComponent> GetAllTargetComponents()
    {
        return targetComponents;
    }

    public void RegisterPerceptionComponent(PerceptionComponent component)
    {
        if (!perceptionComponents.Contains(component))
        {
            perceptionComponents.Add(component);
        }
    }

    public void UnregisterPerceptionComponent(PerceptionComponent component)
    {
        if (perceptionComponents.Contains(component))
        {
            perceptionComponents.Remove(component);
        }
    }

    public void RegisterTargetComponent(TargetComponent component)
    {
        if (!targetComponents.Contains(component))
        {
            targetComponents.Add(component);
        }
    }

    public void UnregisterTargetComponent(TargetComponent component)
    {
        if (targetComponents.Contains(component))
        {
            targetComponents.Remove(component);
        }
    }

    public static PerceptionSystem GetPerceptionSystem()
    {
        return instance;
    }
}
