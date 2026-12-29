using System.Collections;
using UnityEngine;

public class Manager : MonoBehaviour
{
    public bool isInitialized { get; private set; }

    protected IEnumerator Initialize()
    {
        if (!isInitialized)
        {
            yield return InitializeSpecifics();
            isInitialized = true;
        }
        yield return null;
    }

    protected virtual IEnumerator InitializeSpecifics()
    {
        yield return null;
    }
}

public class Manager<T> : Manager where T : Manager
{
    private static T _instance;
    public static T Instance => _instance;
    
    private void Awake()
    {

        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this as T;
        DontDestroyOnLoad(gameObject);

        StartCoroutine(Initialize());
    }
}
