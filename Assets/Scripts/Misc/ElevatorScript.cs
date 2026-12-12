using UnityEngine;

public class ElevatorScript : MonoBehaviour
{
    public bool Elevator, Boss1Trigger, Boss2Trigger;
    public Vector3 Boss1SpawnPosition;
    public Transform CutsceneCameraTarget;
    public GameObject DirectionCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.gameObject.CompareTag("Player"))
        {
            if (Elevator)
            {
                DirectionCanvas.SetActive(true);
                PlayerMovement.instance.OnElevator = true;
                //PlayerMovement.instance.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0;
                PlayerMovement.instance.AvailableJumps = 0;
                //PlayerAttack.instance.Transition();
                //PlayerMovement.instance.Transition();
                //gameObject.transform.GetChild(0).GetComponent<TransitionScript>().CoolTrans();
            }
            if (Boss1Trigger && coll.gameObject.GetComponent<PlayerAttack>().ableToAttack)
            {
                CameraManager.instance.Cutscene(CutsceneCameraTarget);
                GameObject Spawner = GameObject.FindGameObjectWithTag("Spawner");
                Spawner.GetComponent<SpawnerScript>().StartBossEncounter("Boss1", Boss1SpawnPosition);
                
            }
        }
    }
    void OnTriggerExit2D(Collider2D coll)
    {
        if (coll.gameObject.CompareTag("Player"))
        {
            if (Elevator)
            {
                DirectionCanvas.SetActive(false);
               PlayerMovement.instance.OnElevator = false;
PlayerMovement.instance.gameObject.GetComponent<Rigidbody2D>().gravityScale = 1;
                
            if (PlayerMovement.instance.MovementUnlockables[2])
            {
                PlayerMovement.instance.AvailableJumps = 2;
            }
            else
            {

                PlayerMovement.instance.AvailableJumps = 1;
            } 
            }
            

        }
    }
}
