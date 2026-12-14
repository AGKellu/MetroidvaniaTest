using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;
public class SaveLoad : MonoBehaviour
{
    public bool SavedInRoom;
    //[SerializeField] private GameObject SaveCanvas;
    [Header("PlayerVariables")]
    public bool SavedAbleToAttack;
    public int SavedHealth, SavedMaxHealth, SavedMaxAmmo;
    public float SavedEffectiveRange;
    public string SavedRoomName;
    public bool[] BreakableDoors;
    //public double TimeSinceLoad;
    public bool[] SavedOffensiveUnlockables, SavedMovementUnlockables, SavedDefensiveUnlockables, SavedMiscUnlockables;
    //public Vector3 nowPosition;
    private string saveSeparator = "#SAVE-VALUE#";
    public static SaveLoad instance;
    [Header("GameVariables")]
    public float SavedVolume;


    public AudioClip SaveJingle;
    public AudioClip LoadJingle;
    public GameObject MusicManager;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void SavePrefs()
    {
        //AttackUnlockables = PlayerAttack.instance.Unlockables;
        //MovementUnlockables = PlayerMovement.instance.Unlockables;
        //SavedHealth = PlayerAttack.instance.Health;
        //SavedAmmo = PlayerAttack.instance.ammo;
        //SavedMaxHealth = PlayerAttack.instance.maxHealth;
        SavedVolume = AudioListener.volume;
        if (File.Exists(Application.dataPath + "/save.txt"))
        {
            string saveString = File.ReadAllText(Application.dataPath + "/save.txt");
            SaveObject bufferObject = JsonUtility.FromJson<SaveObject>(saveString);
            SavedAbleToAttack = bufferObject.SavedAbleToAttack;
            SavedHealth = bufferObject.SavedHealth;
            //SavedAmmo = bufferObject.SavedAmmo;
            SavedMaxAmmo = bufferObject.SavedMaxAmmo;
            SavedMaxHealth = bufferObject.SavedMaxHealth;
            SavedEffectiveRange = bufferObject.SavedEffectiveRange;
            SavedRoomName = bufferObject.SavedRoomName;
            //AudioListener.volume = saveObject.SavedVolume;
        }


        SaveObject saveObject = new SaveObject
        {
            SavedAbleToAttack = SavedAbleToAttack,
            SavedHealth = SavedHealth,
            //SavedAmmo = SavedAmmo,
            SavedMaxAmmo = SavedMaxAmmo,
            SavedMaxHealth = SavedMaxHealth,
            SavedEffectiveRange = SavedEffectiveRange,
            SavedRoomName = SavedRoomName,
            SavedVolume = SavedVolume
            //SceneName = SceneManager.GetActiveScene().name
        };
        string json = JsonUtility.ToJson(saveObject);
        //string saveString = "" + string.Join(saveSeparator, contents);
        File.WriteAllText(Application.dataPath + "/save.txt", json);
        //GameObject SaveStation = GameObject.Find("SaveStation");
        //SaveStation.GetComponent<SaveStation>().PlayClip(SaveJingle);
        //SaveStation.GetComponent<AudioSource>().clip = SaveJingle;
        //SaveStation.GetComponent<AudioSource>().Play();
        Debug.Log("Saved");
    }
    public void Save()
    {
        SavedAbleToAttack = PlayerAttack.instance.ableToAttack;
        SavedOffensiveUnlockables = PlayerAttack.instance.OffensiveUnlockables;
        SavedDefensiveUnlockables = PlayerAttack.instance.DefensiveUnlockables;
        SavedMovementUnlockables = PlayerMovement.instance.MovementUnlockables;
        SavedMiscUnlockables = PlayerMovement.instance.MiscUnlockables;
        SavedHealth = PlayerAttack.instance.Health;
        //SavedAmmo = PlayerAttack.instance.ammo;
        SavedMaxAmmo = PlayerAttack.instance.maxAmmo;
        SavedMaxHealth = PlayerAttack.instance.maxHealth;
        SavedEffectiveRange = PlayerAttack.instance.EffectiveRange;
        SavedVolume = AudioListener.volume;
        //PlayerMovement.instance.Values.lastRoomSaved = SceneManager.GetActiveScene().name;
        //Debug.Log(PlayerMovement.instance.Values.lastRoomSaved);
        //Disable inputmap UI, Attack, Movement
        //while the game is running,and not at a menu/paused, add time to the in game timer
        //when saving, add that value to the save slot's file
        //when at the main menu, show that value on the save slot

        //string saveSeparator = "#SAVE-VALUE#";
        /* string[] contents = new string[]
         {
             "" + SavedHealth,
             "" + SavedAmmo,
             "" + SavedMaxHealth,
             SceneManager.GetActiveScene().name
         };*/
        SavedRoomName = SceneManager.GetActiveScene().name;
        SaveObject saveObject = new SaveObject
        {
            SavedMovementUnlockables = SavedMovementUnlockables,
            SavedOffensiveUnlockables = SavedOffensiveUnlockables,
            SavedDefensiveUnlockables = SavedDefensiveUnlockables,
            SavedMiscUnlockables = SavedMiscUnlockables,
            SavedAbleToAttack = SavedAbleToAttack,
            SavedHealth = SavedHealth,
            //SavedAmmo = SavedAmmo,   
            
            SavedMaxAmmo = SavedMaxAmmo,
            SavedMaxHealth = SavedMaxHealth,
            SavedEffectiveRange = SavedEffectiveRange,
            SavedRoomName = SavedRoomName,
            SavedVolume = SavedVolume
            //SceneName = SceneManager.GetActiveScene().name
        };
        string json = JsonUtility.ToJson(saveObject);
        //string saveString = "" + string.Join(saveSeparator, contents);
        File.WriteAllText(Application.dataPath + "/save.txt", json);
        GameObject SaveStation = GameObject.Find("SaveStation");
        SaveStation.GetComponent<SaveStation>().PlayClip(SaveJingle);
        //SaveStation.GetComponent<AudioSource>().clip = SaveJingle;
        //SaveStation.GetComponent<AudioSource>().Play();
        Debug.Log("Saved");

    }
    public void LoadPrefs()
    {
        if (File.Exists(Application.dataPath + "/save.txt"))
        {
            string saveString = File.ReadAllText(Application.dataPath + "/save.txt");
            SaveObject saveObject = JsonUtility.FromJson<SaveObject>(saveString);
            AudioListener.volume = saveObject.SavedVolume;
            //string[]contents = saveString.Split(new[] { saveSeparator }, System.StringSplitOptions.None);
            //PlayerAttack.instance.Health = int.Parse(contents[0]);
            //PlayerAttack.instance.ammo = float.Parse(contents[1]);
            // PlayerAttack.instance.maxHealth = int.Parse(contents[2]);
            //PlayerAttack.instance.Health = saveObject.SavedHealth;
            //PlayerAttack.instance.ammo = saveObject.SavedAmmo;
            //PlayerAttack.instance.maxHealth = saveObject.SavedMaxHealth;

            //SaveStation.GetComponent<AudioSource>().clip = LoadJingle;
            //SaveStation.GetComponent<AudioSource>().Play();
        }
        else
        {
            Debug.Log("No save Found!");
        }
    }
    public void Load()
    {
        //put this in the main menu script
        //Instantiate the player, set all of the Playerinstance values to these values 
        //change the position to the save room to load nowposition
        //Enable inputmap UI, attack, movement
        if (File.Exists(Application.dataPath + "/save.txt"))
        {
            string saveString = File.ReadAllText(Application.dataPath + "/save.txt");
            SaveObject saveObject = JsonUtility.FromJson<SaveObject>(saveString);
            //string[]contents = saveString.Split(new[] { saveSeparator }, System.StringSplitOptions.None);
            //PlayerAttack.instance.Health = int.Parse(contents[0]);
            //PlayerAttack.instance.ammo = float.Parse(contents[1]);
            // PlayerAttack.instance.maxHealth = int.Parse(contents[2]);
            PlayerAttack.instance.ableToAttack = saveObject.SavedAbleToAttack;
            PlayerAttack.instance.Health = saveObject.SavedHealth;
            //PlayerAttack.instance.ammo = saveObject.SavedAmmo;
            PlayerAttack.instance.ammo = saveObject.SavedMaxAmmo;
            PlayerAttack.instance.maxAmmo = saveObject.SavedMaxAmmo;
            PlayerAttack.instance.maxHealth = saveObject.SavedMaxHealth;
            PlayerAttack.instance.EffectiveRange = saveObject.SavedEffectiveRange;
            PlayerAttack.instance.OffensiveUnlockables = saveObject.SavedOffensiveUnlockables;
            PlayerAttack.instance.DefensiveUnlockables = saveObject.SavedDefensiveUnlockables;
            PlayerMovement.instance.MovementUnlockables = saveObject.SavedMovementUnlockables;
            PlayerMovement.instance.MiscUnlockables = saveObject.SavedMiscUnlockables;
            //SaveStation.GetComponent<AudioSource>().clip = LoadJingle;
            //SaveStation.GetComponent<AudioSource>().Play();
        }
        else
        {
            Debug.Log("No save Found!");
        }



    }
    public string SetString()
    {
        if (File.Exists(Application.dataPath + "/save.txt"))
        {

            string saveString = File.ReadAllText(Application.dataPath + "/save.txt");
            SaveObject saveObject = JsonUtility.FromJson<SaveObject>(saveString);

            return saveObject.SavedRoomName;
        }
        else
        {
            return null;
        }
    }
    public float SetFloat()
    {
        if (File.Exists(Application.dataPath + "/save.txt"))
        {
            string saveString = File.ReadAllText(Application.dataPath + "/save.txt");
            SaveObject saveObject = JsonUtility.FromJson<SaveObject>(saveString);
            return saveObject.SavedVolume;
        }
        else
        {
            return 0.5f;
        }
    }

    private class SaveObject
    {
        public int SavedHealth, SavedMaxHealth,  SavedMaxAmmo;
        public float SavedEffectiveRange;
        public float SavedVolume;
        public string SavedRoomName;
        public bool SavedAbleToAttack;

    public bool[] SavedOffensiveUnlockables, SavedMovementUnlockables, SavedDefensiveUnlockables, SavedMiscUnlockables;
        //public bool[] SavedAttackUnlockables, SavedMovementUnlockables;
        //public string SceneName;
    }
}
