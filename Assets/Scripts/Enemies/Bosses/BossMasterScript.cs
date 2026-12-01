using UnityEngine;

public class BossMasterScript : MonoBehaviour
{
    public bool Boss1, Boss2, Boss3, Spawner;
    public static BossMasterScript instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            //Grounded = true;
        }
        DontDestroyOnLoad(this);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
