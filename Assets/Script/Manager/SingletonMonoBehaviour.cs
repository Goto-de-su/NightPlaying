using UnityEngine;

public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T s_Instance;

    public static T Instance
    {
        get
        {
            if (s_Instance == null)
            {
                s_Instance = FindFirstObjectByType<T>();

                if (s_Instance == null)
                {
                    GameObject singleObject = new GameObject();
                    s_Instance = singleObject.AddComponent<T>();

                    singleObject.name = typeof(T).ToString();
                    DontDestroyOnLoad(singleObject);
                }
            }

            return s_Instance;
        }
    }

    protected virtual void Awake()
    {
        if (s_Instance == null)
        {
            s_Instance = this as T;
            DontDestroyOnLoad(this.gameObject);
        }
        else if (s_Instance != this)
        {
            Destroy(gameObject);
        }
    }
}
