//using System.Threading.Tasks.Dataflow;
//using System.Numerics;
//using System.Threading.Tasks.Dataflow;
using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    public GameObject BelongsTo;
    public bool OpensFire;
    public bool OpensIce;
    public Vector3 mousePos;
    private Camera mainCam;
    public float force;
    private Vector3 MoveVector;
    public int Damage;

    void Start()
    {
        Destroy(this.gameObject, 2);
        //Debug.Log(mousePos);
        /*mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        Vector3 direction = mousePos - transform.position;
        Vector3 rotation = transform.position - mousePos;
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(direction.x, direction.y).normalized * force;
        float rot = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rot * 90);
        */
        //        GetComponent<Rigidbody2D>().linearVelocity = transform.forward * 5;
        MoveVector = (mousePos - transform.position).normalized * force;
    }
    void Update()
    {
        float step = force * Time.deltaTime;
        //transform.position = Vector3.MoveTowards(transform.position, mousePos, step);
        //Vector3 newRotate = Vector3.RotateTowards(transform.forward, (mousePos - transform.position), 1f, 0.0f); // Angle towards the player
        //Vector2 newRotate = (mousePos - transform.position);
        //transform.rotation = Quaternion.LookRotation(newRotate);
        //transform.position += MoveVector *  3* Time.deltaTime;
        //var lookPos = mousePos - transform.position;
        //lookPos.y = 0;
        //var rotation = Quaternion.LookRotation(lookPos);
        //transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 2);
        //transform.up = MoveVector;
        Vector3 targ =mousePos;
            targ.z = 0f;

            Vector3 objectPos = transform.position;
            targ.x = targ.x - objectPos.x;
            targ.y = targ.y - objectPos.y;

            float angle = Mathf.Atan2(targ.y, targ.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        transform.position += MoveVector * 3 * Time.deltaTime;
        
        //Debug.Log(transform.position);
    }

    void OnTriggerEnter2D(Collider2D attackHitbox)
    {
        //GameObject Player = GameObject.FindGameObjectWithTag("Player");
        /*if (attackHitbox.gameObject.CompareTag("Player") && !BelongsTo == attackHitbox.gameObject)
        {
            attackHitbox.gameObject.GetComponent<PlayerAttack>().TakeDamage(BelongsTo.GetComponent<EnemyAttack>().EnemyCurrentAttack.Damage);
            Destroy(gameObject, 0);
        }*/
        if (attackHitbox.gameObject.CompareTag("Player") && !BelongsTo.CompareTag("Player"))
        {
            PlayerAttack.instance.TakeDamage(BelongsTo.GetComponent<EnemyAttack>().EnemyCurrentAttack.Damage);
            Destroy(gameObject, 0);
        }
        else if (attackHitbox.gameObject.CompareTag("Hurtbox") && !BelongsTo.CompareTag("Enemy"))
        {
            attackHitbox.gameObject.transform.parent.gameObject.GetComponent<EnemyAttack>().TakeDamage(Damage);
        }
        else if (attackHitbox.gameObject.CompareTag("Door") && BelongsTo.CompareTag("Player"))
        {

            attackHitbox.gameObject.GetComponent<DoorScript>().OpenDoor(OpensFire, OpensIce, false);
            Destroy(gameObject, 0);
        }
    }
    void OnTriggerExit2D(Collider2D rangeCircle)
    {
       // Debug.Log(rangeCircle.gameObject.name);
        if (rangeCircle.gameObject.name == "RangeCircle")
        {
            Debug.Log("Leaving effective range.\nDestroy.");
            Destroy(this.gameObject, 0);
            return;
        }
    }
}
