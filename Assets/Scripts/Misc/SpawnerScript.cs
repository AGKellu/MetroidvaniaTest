using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
//using System.Diagnostics;
public class SpawnerScript : MonoBehaviour
{
    public GameObject[] GOsInScene;
    public Vector3[] GOPositions;
    public PlayerSOScript Vals;
    public GameObject LeftDoor;
    //public GameObject LeftTrans;
    public GameObject RightDoor;
    //public GameObject RightTrans;
    public GameObject Boss1;
    //public Vector3 Boss1SpawnPos;
    
    //public GameObject Camera;
    //public GameObject Player;
    //public GameObject EyeBat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Spawn();
    }
    // void OnEnable()
    // {
    //  SceneManager.sceneLoaded += ChangePlayer;
    //}
    //void OnDisable()
    //{
    //   SceneManager.sceneLoaded -= ChangePlayer;
    // }
    // private void ChangePlayer(Scene current, LoadSceneMode mode)
    // {
    //  Debug.Log("Send Player to " + current.name);

    //Debug.Log(current.name + " has changed to " + newScene.name);
    //}
    public void PlayerCheck(GameObject doorToSpawnTo, bool loaded)
    {
        GameObject Player = GameObject.FindGameObjectWithTag("Player");
        //GameObject Camera = GameObject.FindGameObjectWithTag("MainCamera");
        //Player.GetComponent<PlayerAttack>().Camera = Camera;
        //SceneManager.MoveGameObjectToScene(Player, gameObject.scene);
        //Debug.Log("Please exist");
        //Debug.Log(Player.GetComponent<PlayerAttack>().Camera);
        //Debug.Log(Player.GetComponent<PlayerMovement>().Camera);
        //Player.GetComponent<PlayerMovement>().Camera = null;
        //Player.GetComponent<PlayerMovement>().Camera = Camera;
        // Player.GetComponent<PlayerAttack>().Camera = Camera;
        //Debug.Log(doorToSpawnTo);
        if (loaded)
        {
            Player.transform.position = doorToSpawnTo.GetComponent<SaveStation>().nowPosition;
            // if (Player.GetComponent<AudioSource>().isPlaying)
            //{

            //  Player.GetComponent<AudioSource>().Stop();
            //}
            

           // GameObject SaveStation = GameObject.Find("SaveStation");
            doorToSpawnTo.GetComponent<SaveStation>().PlayClip(SaveLoad.instance.LoadJingle);
            //doorToSpawnTo.GetComponent<AudioSource>().clip = doorToSpawnTo.GetComponent<SaveStation>().Load;
            //doorToSpawnTo.GetComponent<AudioSource>().Play();

            //Player.transform.position = doorToSpawnTo.GetComponent<SaveStation>().nowPosition;
        }
        else
        {
            Player.transform.position = doorToSpawnTo.transform.GetChild(0).gameObject.GetComponent<TransitionScript>().nowPosition;
           
            // Player.transform.position = doorToSpawnTo.transform.GetChild(0).gameObject.GetComponent<TransitionScript>().nowPosition;

        }
        // Player.transform.position = 
        //The following works if spawning at certain doors dont 
        /*if (Player.transform.rotation == Quaternion.Euler(0f, 0f, 0f))
        {
            Player.transform.position = LeftTrans.GetComponent<TransitionScript>().nowPosition;
            LeftDoor.GetComponent<DoorScript>().Close();
        }
        else if (Player.transform.rotation == Quaternion.Euler(0f, 180f, 0f))
        {
            Player.transform.position = RightTrans.GetComponent<TransitionScript>().nowPosition;
            RightDoor.GetComponent<DoorScript>().Close();
        }*/


        // Player.transform.localScale = Vals.currentRotation;
    }
    public void TurnOffDoor(GameObject Door)
    {
        Door.GetComponent<Animator>().enabled = false;
        Door.GetComponent<BoxCollider2D>().enabled = false;
        Door.GetComponent<SpriteRenderer>().enabled = false;
    }
    //
    public void Spawn()
    {
        /*int countLoaded = SceneManager.sceneCount;
        Scene[] loadedScenes = new Scene[countLoaded];
        for (int i= 0; i<countLoaded; i++)
        {
            loadedScenes[i] = SceneManager.GetSceneAt(i);
            if (loadedScenes[i] !=gameObject.scene)
        {
            Debug.Log("Unload " + loadedScenes[i].name);
        }
        }*/
        //GetArray of scenes, if gameObject doesnt belong to scene x, unload scene x

        for (int i = 0; i < GOsInScene.Length; i++)
        {
            GameObject GO = Instantiate(GOsInScene[i], GOPositions[i], Quaternion.identity);
            if (GO.scene != gameObject.scene)
            {
                SceneManager.MoveGameObjectToScene(GO, gameObject.scene);
            }

        }
    }
    public void StartBossEncounter(string WhichBoss, Vector3 BossSpawnPos)
    {
        switch(WhichBoss)
        {
            case "Boss1":
                GameObject Boss = Instantiate(Boss1, BossSpawnPos, Quaternion.identity);
                break;
        }
    }
    
}
