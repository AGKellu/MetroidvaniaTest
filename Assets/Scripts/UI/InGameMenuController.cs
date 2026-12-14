using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class InGameMenuController : MonoBehaviour
{
    public GameObject PlayerAbilityScreen;
    public GameObject HealthBG;
    //public GameObject InMenuHealthBG;
    public GameObject AmmoBG;
    //public Vector3 UnhurtColor;
    //public Vector3 HurtColor;
    public Color HurtColor;
    public Color UnHurtColor;
    public GameObject HealthTick;
    //[Header("OffensiveBG")]
    public GameObject OffensiveBG;
    //[Header("DefensiveBG")]
    public GameObject DefensiveBG;
    //[Header("MovementBG")]
    public GameObject MovementBG;
    //[Header("MiscBG")]
    public GameObject MiscBG;
    public static InGameMenuController instance;
    public bool reloadingOutOfMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    public void ToggleMenu()
    {
        if (PlayerAbilityScreen.activeSelf)
        {
            InputSystem.actions.FindActionMap("Move").Enable();
            InputSystem.actions.FindActionMap("Attacks").Enable();
            PlayerAbilityScreen.SetActive(false);
            if (reloadingOutOfMenu)
            {
                PlayerAttack.instance.reloading = true;
            }

        }
        else
        {

            InputSystem.actions.FindActionMap("Move").Disable();
            InputSystem.actions.FindActionMap("Attacks").Disable();
            //SetHealth();
            if (PlayerAttack.instance.reloading)
            {
                reloadingOutOfMenu = true;
                PlayerAttack.instance.reloading = false;
            }
            else
            {
                reloadingOutOfMenu = false;
            }
            PlayerAbilityScreen.SetActive(true);
            CheckAbilities();
        }
    }
    public void CheckAbilities()
    {
        bool[] OffensiveUnlockables = PlayerAttack.instance.OffensiveUnlockables;
        for (int i = 0; i < OffensiveUnlockables.Length; i++)
        {
            Debug.Log(OffensiveUnlockables[i]);
            Debug.Log(OffensiveBG.transform.GetChild(i).gameObject.transform.GetChild(0).gameObject.GetComponent<TMP_Text>().text);
        }
        bool[] DefensiveUnlockables = PlayerAttack.instance.DefensiveUnlockables;
        bool[] MovementUnlockables = PlayerMovement.instance.MovementUnlockables;
        bool[] MiscUnlockables = PlayerMovement.instance.MiscUnlockables;
    }
    public void SetHealth()
    {
        if (HealthBG.transform.childCount < PlayerAttack.instance.maxHealth)
        {
            for (int i = HealthBG.transform.childCount; i < PlayerAttack.instance.maxHealth; i++)
            {
                GameObject HealthBox = Instantiate(HealthTick, new Vector2(0, 0), Quaternion.identity, HealthBG.transform);

                //GameObject InMenuHealthBox = Instantiate(HealthTick, new Vector2(0, 0), Quaternion.identity, InMenuHealthBG.transform);
                //Debug.Log(i + " number of ticks should be spawned");
            }
        }
    }
    public void SetAmmo()
    {
        if (AmmoBG.transform.childCount < PlayerAttack.instance.maxAmmo)
        {
            for (int i = AmmoBG.transform.childCount; i < PlayerAttack.instance.maxAmmo; i++)
            {
                GameObject AmmoBox = Instantiate(HealthTick, new Vector2(0, 0), Quaternion.identity, AmmoBG.transform);

                //GameObject InMenuHealthBox = Instantiate(HealthTick, new Vector2(0, 0), Quaternion.identity, InMenuHealthBG.transform);
                //Debug.Log(i + " number of ticks should be spawned");
            }
        }
    }
    void Update()
    {
        
        /*if (PlayerAttack.instance.reloading && (PlayerAttack.instance.ammo < PlayerAttack.instance.maxAmmo))
        {
            AmmoBG.transform.GetChild(PlayerAttack.instance.ammo).GetComponent<Image>().fillAmount += 0.1f;
            if (AmmoBG.transform.GetChild(PlayerAttack.instance.ammo).GetComponent<Image>().fillAmount ==1 )
            {
                PlayerAttack.instance.ammo++;
            }
        }*/
    }
    public void UpdateAmmo(int ammo)
    {
        //check player ammo 
        //if player ammo > 0, turn AmmoBG.transform.GetChild(Ammo).image.fillAmount = 0
        //Debug.Log(AmmoBG.transform.GetChild(ammo).GetComponent<Image>().fillAmount);
        AmmoBG.transform.GetChild(ammo).GetComponent<Image>().fillAmount = 0;
    }
    public void ReloadAmmo()
    {

    }
    public void TakeDamage(int Damage)
    {
        HealthBG.transform.GetChild(Damage).gameObject.GetComponent<Image>().color = HurtColor;
        //HealthBG.transform.GetChild(HealthBG.transform.childCount - Damage);
        //CurrentHealth - Attack Damage 
        /*for (int i = HealthBG.transform.childCount; i >= (PlayerAttack.instance.Health - Damage); i--)
        {
            HealthBG.transform.GetChild(i-1).gameObject.GetComponent<Image>().color = HurtColor;
            //Debug.Log(HealthBG.transform.GetChild(i-1).gameObject.name);
        }*/
    }
    public void HealDamage(int Damage)
    {
        HealthBG.transform.GetChild(Damage).gameObject.GetComponent<Image>().color = UnHurtColor;
    }
    
}
