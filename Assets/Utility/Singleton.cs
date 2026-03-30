using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            return _instance;
        }
    }

    protected virtual void Awake()
    {
        if( _instance is not null && _instance != this )
        {
            Destroy( gameObject );
        }
        else
        {
            _instance = this as T;
            transform.SetParent( null );
            transform.position = new Vector3( 0f, 0f, 0f );
            DontDestroyOnLoad( gameObject );
        }
    }
}
