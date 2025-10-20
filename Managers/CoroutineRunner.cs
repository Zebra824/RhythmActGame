using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineRunner : SingletonMonoBase<CoroutineRunner>
{
    public void InitCoroutine(IEnumerator coroutine)
    {
        StartCoroutine(coroutine);
    }
}
