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
    public Sprite AbilitySprite;
    public Sprite LockSprite;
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
    public GameObject LastSelectedGO;
    public string[] OAbilityNames;
    public string[] DAbilityNames;
    public string[] MAbilityNames;
    public string[] MiAbilityNames;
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

            LastSelectedGO = EventSystem.current.currentSelectedGameObject;

        }
        else
        {
            //bool[] OUnlockables = PlayerAttack.instance.OffensiveUnlockables;
            //bool[] DUnlockables = PlayerAttack.instance.DefensiveUnlockables;
            //bool[] MUnlockables = PlayerMovement.instance.MovementUnlockables;
            //bool[] MiUnlockables = PlayerMovement.instance.MiscUnlockables;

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
            if (LastSelectedGO != null)
            {
                EventSystem.current.SetSelectedGameObject(LastSelectedGO);
            }
            else
            {
                //Debug.Log(OffensiveBG.transform.GetChild(0).gameObject.name);
                EventSystem.current.SetSelectedGameObject(OffensiveBG.transform.GetChild(0).gameObject);
            }
            PlayerAbilityScreen.SetActive(true);

            CheckAbilities();
        }
    }
    public void CheckAbilities()
    {
        for (int i = 0; i < PlayerAttack.instance.OffensiveUnlockables.Length; i++)
        {
            if (PlayerAttack.instance.OffensiveUnlockables[i])
            {

                //Debug.Log(OffensiveUnlockables[i]);

                OffensiveBG.transform.GetChild(i).gameObject.GetComponent<Image>().sprite = AbilitySprite;

                //Debug.Log(OffensiveBG.transform.GetChild(i).gameObject.transform.GetChild(0).gameObject.GetComponent<TMP_Text>().text);

                TMP_Text TextBoxText = OffensiveBG.transform.GetChild(i).gameObject.transform.GetChild(0).gameObject.GetComponent<TMP_Text>();
                TextBoxText.text = OAbilityNames[i];
                //OffensiveBG.transform.GetChild(i).gameObject.GetComponent<TMP_Text>().text = OAbilityNames[i];
            }
            else
            {
                OffensiveBG.transform.GetChild(i).gameObject.GetComponent<Image>().sprite = LockSprite;

            }
        }
        /*bool[] OffensiveUnlockables = PlayerAttack.instance.OffensiveUnlockables;
        for (int i = 0; i < OffensiveUnlockables.Length; i++)
        {
            Debug.Log(OffensiveUnlockables[i]);
            Debug.Log(OffensiveBG.transform.GetChild(i).gameObject.transform.GetChild(0).gameObject.GetComponent<TMP_Text>().text);
        }
        bool[] DefensiveUnlockables = PlayerAttack.instance.DefensiveUnlockables;
        bool[] MovementUnlockables = PlayerMovement.instance.MovementUnlockables;
        bool[] MiscUnlockables = PlayerMovement.instance.MiscUnlockables;*/
    }
    public void SwitchAbility(GameObject Button)
    {
        //Debug.Log(Button.transform.parent.gameObject.name);
        //Debug.Log(Button.transform.GetSiblingIndex());
        if (Button.transform.parent.gameObject == OffensiveBG)
        {
            //Debug.Log("Get Offensive Abilities");
            if (Button.transform.GetChild(0).GetComponent<TMP_Text>().text == "Locked")
            {

            }
            else
            {
                PlayerAttack.instance.OffensiveUnlockables[Button.transform.GetSiblingIndex()] = !PlayerAttack.instance.OffensiveUnlockables[Button.transform.GetSiblingIndex()];
                if (Button.GetComponent<Image>().sprite == AbilitySprite)
                {
                    Button.GetComponent<Image>().sprite = LockSprite;
                }
                else
                {
                    Button.GetComponent<Image>().sprite = AbilitySprite;

                }
            }
        }
        else if (Button.transform.parent.gameObject == DefensiveBG)
        {
            //Debug.Log("Get Defensive Abilities");
            if (Button.transform.GetChild(0).GetComponent<TMP_Text>().text == "Locked")
            {

            }
            else
            {
                PlayerAttack.instance.DefensiveUnlockables[Button.transform.GetSiblingIndex()] = !PlayerAttack.instance.DefensiveUnlockables[Button.transform.GetSiblingIndex()];
                if (Button.GetComponent<Image>().sprite == AbilitySprite)
                {
                    Button.GetComponent<Image>().sprite = LockSprite;
                }
                else
                {
                    Button.GetComponent<Image>().sprite = AbilitySprite;

                }
            }
        }
        else if (Button.transform.parent.gameObject == MovementBG)
        {
            //Debug.Log("Get Movement Abilities");
            if (Button.transform.GetChild(0).GetComponent<TMP_Text>().text == "Locked")
            {

            }
            else
            {
                PlayerMovement.instance.MovementUnlockables[Button.transform.GetSiblingIndex()] = !PlayerMovement.instance.MovementUnlockables[Button.transform.GetSiblingIndex()];
                if (Button.GetComponent<Image>().sprite == AbilitySprite)
                {
                    Button.GetComponent<Image>().sprite = LockSprite;
                }
                else
                {
                    Button.GetComponent<Image>().sprite = AbilitySprite;

                }
            }
        }
        else if (Button.transform.parent.gameObject == MiscBG)
        {
            //Debug.Log("Get Misc Abilities");
            if (Button.transform.GetChild(0).GetComponent<TMP_Text>().text == "Locked")
            {

            }
            else
            {
                PlayerMovement.instance.MiscUnlockables[Button.transform.GetSiblingIndex()] = !PlayerMovement.instance.MiscUnlockables[Button.transform.GetSiblingIndex()];
                if (Button.GetComponent<Image>().sprite == AbilitySprite)
                {
                    Button.GetComponent<Image>().sprite = LockSprite;
                }
                else
                {
                    Button.GetComponent<Image>().sprite = AbilitySprite;

                }
            }
        }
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
