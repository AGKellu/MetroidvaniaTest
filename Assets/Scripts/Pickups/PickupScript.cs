using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class PickupScript : MonoBehaviour
{
    public string AbilityUnlocked;
    public AudioSource audioSource;
    //public AudioClip FanfareClip;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    void UnlockAbility(string Ability, GameObject Player)
    {
        if (Ability == "NormalShot")
        {

            Player.GetComponent<PlayerAttack>().ableToAttack = true;
            StartCoroutine(Timer());
        }
        if (Ability == "LongBeam")
        {
            Player.GetComponent<PlayerAttack>().EffectiveRange = 1.25f;
        }
    }
    void OnTriggerEnter2D(Collider2D Coll)
    {
        //if (Coll.gameObject.name == "NormalShot")
        //{
        if (Coll.gameObject.CompareTag("Player"))
        {

            UnlockAbility(AbilityUnlocked, Coll.gameObject);
            
        }
        //}
        //if (Coll.gameObject.name == "LongBeam")
        //{
        //  Coll.gameObject.GetComponent<PlayerAttack>().EffectiveRange = 1.25f;
        //}
    }
    IEnumerator Timer()
    {
        Debug.Log("Play fanfare for 3 seconds, stop attack and movement");
        InputSystem.actions.FindActionMap("Attacks").Disable();
         PlayerMovement.instance.StopAllMovement();
        SaveLoad.instance.MusicManager.GetComponent<AudioSource>().Pause();
        audioSource.Play();
        yield return new WaitForSeconds(3);
        SaveLoad.instance.MusicManager.GetComponent<AudioSource>().UnPause();
        PlayerMovement.instance.AllowMovement();
        InputSystem.actions.FindActionMap("Attacks").Enable();
        Destroy(gameObject);
    }
}
