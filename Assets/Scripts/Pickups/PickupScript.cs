using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class PickupScript : MonoBehaviour
{
    public string AbilityUnlocked;
    public AudioSource audioSource;
    public bool HealthDrop;
    //public AudioClip FanfareClip;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (HealthDrop)
        {
            Destroy(gameObject, 3);
        }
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
            //StartCoroutine(Timer());
        }
        if (Ability == "LongBeam")
        {
            Player.GetComponent<PlayerAttack>().EffectiveRange = 1.25f;
        }
        if (Ability == "HealthPickup")
        {
            PlayerAttack.instance.maxHealth++;
            InGameMenuController.instance.SetHealth();
        }
        if (Ability == "AmmoPickup")
        {
            PlayerAttack.instance.maxAmmo++;
            InGameMenuController.instance.SetAmmo();   
        }
        StartCoroutine(Timer());
    }
    void OnTriggerEnter2D(Collider2D Coll)
    {
        //if (Coll.gameObject.name == "NormalShot")
        //{
        if (Coll.gameObject.CompareTag("Player"))
        {
            if (HealthDrop)
            {
                if (PlayerAttack.instance.Health < PlayerAttack.instance.maxHealth)
                {

                    //InGameMenuController.instance.SetHealth();
                    InGameMenuController.instance.HealDamage(PlayerAttack.instance.Health);
                    PlayerAttack.instance.Health++;
                }
                Destroy(gameObject, 0);
            }
            else
            {
                
            UnlockAbility(AbilityUnlocked, Coll.gameObject);
            }
            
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
        InputSystem.actions.FindActionMap("UI").Disable();
         PlayerMovement.instance.StopAllMovement();
        SaveLoad.instance.MusicManager.GetComponent<AudioSource>().Pause();
        audioSource.Play();
        yield return new WaitForSeconds(3);
        SaveLoad.instance.MusicManager.GetComponent<AudioSource>().UnPause();
        PlayerMovement.instance.AllowMovement();
        InputSystem.actions.FindActionMap("Attacks").Enable();
        InputSystem.actions.FindActionMap("UI").Enable();
        Destroy(gameObject);
    }
}
