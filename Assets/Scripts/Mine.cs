using System.Collections.Generic;
using UnityEngine;


public abstract class Registry<T> : MonoBehaviour where T : Registry<T>
{
    public static readonly List<T> All = new List<T>();

/*    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => All.Clear();*/

    protected virtual void OnEnable() => All.Add((T)this);
    protected virtual void OnDisable() => All.Remove((T)this);
}

public class Mine : Registry<Mine>
{
    
}
