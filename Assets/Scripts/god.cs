using UnityEngine;

public class god : MonoBehaviour
{
    static public god instance;
    static public int kca = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    void Update()
    {
        kca = kcal.kcl;
    }
}
