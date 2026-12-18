using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.IO;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
public class MainMenuController : MonoBehaviour
{
    [Header("VolumeSetting")]
    [SerializeField] private TMP_Text volumeTextVolume = null;
    [SerializeField] private Slider volumeSlider = null;
    [SerializeField] private float defaultVolume = .5f;

    [Header("Gameplay Settings")]
    [SerializeField] private TMP_Text ControllerSensTextValue = null;
    [SerializeField] private Slider controllerSensSlider = null;
    [SerializeField] private float defaultSen = .5f;
    public float mainControllerSens;

    [Header("Toggle Settings")]
    [SerializeField] private Toggle invertYToggle = null;

    [Header("Graphics Settings")]
    [SerializeField] private Slider brightnessSlider = null;
    [SerializeField] private TMP_Text brightnessTextValue = null;
    [SerializeField] private float defaultBrightness = 1;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Toggle fullscreenToggle;
    //private int _qualityLevel;
    private bool _isFullScreen;
    private float _brightnessLevel;
    public TMP_Dropdown resolutionDropdown;
    private Resolution[] resolutions;
    //private List<double> ValidFrameRates;
    private List<int> ValidFrameRates = new List<int>();
    [Header("ConfirmationPrompt")]
    [SerializeField] private GameObject confirmationPrompt = null;

    [Header("Levels To Load")]
    public string _newGameLevel;
    //public Scene loadGameLevel;

    public string loadGameLevel;
    //[SerializeField] private GameObject CameraManager;
    //[SerializeField] private GameObject noSavedGameDialog = null;

    //[Header("Resolution Dropdowns")]


    [Header("LoadingScreen")]
    public GameObject loadingScreen;
    public Image loadingBarFill;
    [Header("Player")]
    [SerializeField] private PlayerSOScript Values;
    [SerializeField] private GameObject Player;
    [Header("Buttons")]
    [SerializeField] private GameObject NewGameButton;
    [SerializeField] private GameObject GraphicsButton;
    [SerializeField] private GameObject GraphicsApplyButton;

    //[SerializeField] private GameObject 

    //[Header("Hate")]
    //public GameObject PlayerFighter;
    //public SaveLoad SaveLoad;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();
        qualityDropdown.ClearOptions();
        List<string> options = new List<string>();
        List<string> refreshOptions = new List<string>();
        int currentResolutionIndex = 0;
        int currentRefreshRateIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)
        {

            //double FrameRate = resolutions[i].refreshRateRatio.value;
            //Debug.Log(Mathf.RoundToInt((float)FrameRate));
            //ValidFrameRates.Add(Mathf.RoundToInt((float)FrameRate));
            string option = resolutions[i].width + " x " + resolutions[i].height;
            string FrameRate = Mathf.RoundToInt((float)resolutions[i].refreshRateRatio.value).ToString(); 
            options.Add(option);
            refreshOptions.Add(FrameRate);
            if (resolutions[i].width == Screen.width && resolutions[i].height == Screen.height)
            {
                currentResolutionIndex = i;
                if (resolutions[i].refreshRateRatio.value == Screen.currentResolution.refreshRateRatio.value)
                {
                    currentRefreshRateIndex = i;
                }
            }
            
        }
        resolutionDropdown.AddOptions(options);
        qualityDropdown.AddOptions(refreshOptions);
        resolutionDropdown.value = currentResolutionIndex;
        qualityDropdown.value = currentRefreshRateIndex;
        resolutionDropdown.RefreshShownValue();
        qualityDropdown.RefreshShownValue();
        
        //Debug.Log(SaveLoad.instance.SetFloat());
        //AudioListener.volume = SaveLoad.instance.SetFloat();
        SaveLoad.instance.LoadPrefs();
        EventSystem.current.SetSelectedGameObject(NewGameButton);

    }
    public void SetMenu(GameObject SelectedGameObject)
    {
        EventSystem.current.SetSelectedGameObject(SelectedGameObject);
    }
    /*public void SetMenu(string menuName)
    {
        if (menuName == "Main")
        {
            EventSystem.current.SetSelectedGameObject(NewGameButton);
        }
        if (menuName == "Options")
        {
            EventSystem.current.SetSelectedGameObject(GraphicsButton);

        }
        if (menuName == "GraphicsOptions")
        {
            EventSystem.current.SetSelectedGameObject(GraphicsApplyButton);
        }
        
    }*/

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, _isFullScreen);
    }

    public void NewGameDialogYes()
    {
        StartCoroutine(LoadNewGameScene());

    }
    IEnumerator LoadNewGameScene()
    {
        //IEnumerator LoadSceneAsync()
        //{

        //SceneSwapManager.instance.DisablePlayer();
        Scene currentScene = SceneManager.GetActiveScene();

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(_newGameLevel, LoadSceneMode.Additive);
        while (!asyncLoad.isDone)
        {
            loadingScreen.SetActive(true);
            loadingBarFill.fillAmount = asyncLoad.progress;
            yield return null;

        }
        Player.SetActive(true);
        //Player.AddComponent<AudioListener>();
        SceneManager.MoveGameObjectToScene(Player, SceneManager.GetSceneByName(_newGameLevel));
        GameObject[] Doors = GameObject.FindGameObjectsWithTag("Door");
        GameObject SpawnDoor = null;
        foreach (GameObject Door in Doors)
        {
            if (Door.scene.name == _newGameLevel)
            {
                if (Door.name == "LeftDoor")
                {
                    SpawnDoor = Door;
                }
                //Debug.Log(Door.name);
            }
        }
        GameObject[] Spawners = GameObject.FindGameObjectsWithTag("Spawner");
        for (int i = 0; i < Spawners.Length; i++)
        {
            //Debug.Log(Spawners[i].scene.name);
            if (Spawners[i].scene.name == _newGameLevel)
            {
                Spawners[i].GetComponent<SpawnerScript>().PlayerCheck(SpawnDoor, false);
            }
        }
        GameObject Music = GameObject.Find("MusicManager");
        Music.GetComponent<AudioSource>().volume = AudioListener.volume;

        //Music.GetComponent<AudioSource>().volume = AudioListener.volume;
        Music.GetComponent<AudioListener>().enabled = true;
        //Music.GetComponent<AudioSource>().Pause();
        Music.GetComponent<AudioSource>().Play();
        //CameraManager.instance.gameObject.SetActive(true);
        /*CameraManager.instance.Load();
        GameObject[] Boundaries = GameObject.FindGameObjectsWithTag("Boundary");
        foreach (GameObject Boundary in Boundaries)
        {
            if (Boundary.scene.name == _newGameLevel)
            {
                CameraManager.instance.PlayerFollowCam.GetComponent<CinemachineConfiner2D>().BoundingShape2D = Boundary.GetComponent<BoxCollider2D>();
            }
        }*/
        //PlayerMovement.instance.Spawn(false);
        //SceneSwapManager.instance.EnablePlayer();
        SceneManager.UnloadSceneAsync(currentScene);

    }
    public void LoadGameDialogYes()
    {
        //loadGamelevel = Saveslot number SceneManager.GetSceneByName(loadgamelevel)
        StartCoroutine(LoadGameScene());
    }
    IEnumerator LoadGameScene()
    {
        //SceneSwapManager.instance.DisablePlayer();
        Scene currentScene = SceneManager.GetActiveScene();
        //string saveSeparator = "#SAVE-VALUE#";
        //string saveString = File.ReadAllText(Application.dataPath + "/save.txt");
        //string[] contents = saveString.Split(new[] { saveSeparator }, System.StringSplitOptions.None);
        //loadGameLevel = contents[3];
        if (File.Exists(Application.dataPath + "/save.txt"))
        {
            loadGameLevel = SaveLoad.instance.SetString();
            //Debug.Log(loadGameLevel);
            //yield return null;
            //Debug.Log(saveObject.SavedRoomName);
            //yield return null;
            //loadGameLevel = saveObject.SavedRoomName;

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(loadGameLevel, LoadSceneMode.Additive);
            while (!asyncLoad.isDone)
            {
                loadingScreen.SetActive(true);
                loadingBarFill.fillAmount = asyncLoad.progress;
                yield return null;

            }
            Player.SetActive(true);
            SaveLoad.instance.Load();
            // Player.AddComponent<AudioListener>();
            SceneManager.MoveGameObjectToScene(Player, SceneManager.GetSceneByName(loadGameLevel));

            GameObject SaveStation = GameObject.Find("SaveStation");
            GameObject Spawner = GameObject.Find("Spawner");
            if (SaveStation)
            {

                //SaveStation.GetComponent<SaveLoad>().Load();
                Spawner.GetComponent<SpawnerScript>().PlayerCheck(SaveStation, true);
                SaveStation.GetComponent<AudioSource>().volume = AudioListener.volume;

            }

            GameObject Music = GameObject.Find("MusicManager");
            //Music.SetActive(true);
            Music.GetComponent<AudioSource>().volume = AudioListener.volume;
            Music.GetComponent<AudioListener>().enabled = true;
            Music.GetComponent<AudioSource>().Pause();
            /* CameraManager.instance.Load();
             GameObject[] Boundaries = GameObject.FindGameObjectsWithTag("Boundary");
             foreach (GameObject Boundary in Boundaries)
             {
                 if (Boundary.scene.name == _newGameLevel)
                 {
                     CameraManager.instance.PlayerFollowCam.GetComponent<CinemachineConfiner2D>().BoundingShape2D = Boundary.GetComponent<BoxCollider2D>();
                 }
             }*/
            SceneManager.UnloadSceneAsync(currentScene);


        }
        else
        {
            Debug.Log("No save found!");
        }
        //ReadText from Application.dataPath + "/save.txt" to find name of scene to load
        //loadGameLevel = string above
        //The number in contents[x] needs to be changed when adding more things to save/load

    }
    /* public void Load()
     {
         string saveString = File.ReadAllText(Application.dataPath + "/save.txt");
         Debug.Log(saveString);
     }*/
    public void ExitButton()
    {
        Application.Quit();
        Debug.Log("Exiting Game...");
    }
    public void SetVolume(float volume)
    {

        float AudioFloat = Mathf.Round(volume * 10f) / 10f;
        //_brightnessLevel = brightnessFloat;
        //brightnessTextValue.text = _brightnessLevel.ToString("0.0");
        AudioListener.volume = AudioFloat;

        volumeTextVolume.text = AudioListener.volume.ToString("0.0");
    }
    public void VolumeApply()
    {
        // Debug.Log(volumeSlider.value);
        // SetVolume(volumeSlider.value);
        // PlayerPrefs.SetFloat("masterVolume", AudioListener.volume);
        //SaveLoad.instance.Save();
        StartCoroutine(ConfirmationBox());
    }
    public void GameplayApply()
    {
        if (invertYToggle.isOn)
        {
            // PlayerPrefs.SetInt("masterInvertY", 1);
        }
        else
        {
            // PlayerPrefs.SetInt("masterInvertY", 0);
        }
        //PlayerPrefs.SetFloat("masterSen", mainControllerSens);
        StartCoroutine(ConfirmationBox());
    }
    public void SetBrightness(float brightness)
    {
        float brightnessFloat = Mathf.Round(brightness * 10f) / 10f;
        _brightnessLevel = brightnessFloat;
        brightnessTextValue.text = _brightnessLevel.ToString("0.0");
    }
    public void SetFullscreen(bool isfullscreen)
    {
        _isFullScreen = isfullscreen;
    }
    /*public void SetQuality(int QualityIndex)
    {
        _qualityLevel = QualityIndex;
    }*/
    public void GraphicsApply()
    {
        //PlayerPrefs.SetFloat("masterBrightness", _brightnessLevel);
        // PlayerPrefs.SetInt("masterQuality", _qualityLevel);
        //QualitySettings.SetQualityLevel(_qualityLevel);
        // PlayerPrefs.SetInt("masterFullscreen", (_isFullScreen ? 1 : 0));
        Screen.fullScreen = _isFullScreen;
        StartCoroutine(ConfirmationBox());
    }
    public void SetControllerSens(float sensitivity)
    {
        float sensFloat = Mathf.Round(sensitivity * 10f) / 10f;
        mainControllerSens = sensFloat;
        ControllerSensTextValue.text = mainControllerSens.ToString("F1");
    }
    public void ResetButton(string MenuType)
    {
        if (MenuType == "Audio")
        {
            AudioListener.volume = defaultVolume;
            volumeSlider.value = defaultVolume;
            volumeTextVolume.text = defaultVolume.ToString("0.0");
            VolumeApply();
        }
        if (MenuType == "Gameplay")
        {
            ControllerSensTextValue.text = defaultSen.ToString("0");
            controllerSensSlider.value = defaultSen;
            mainControllerSens = defaultSen;
            invertYToggle.isOn = false;
            GameplayApply();
        }
        if (MenuType == "Graphics")
        {
            brightnessSlider.value = defaultBrightness;
            brightnessTextValue.text = defaultBrightness.ToString("0.0");
            qualityDropdown.value = 1;
            QualitySettings.SetQualityLevel(1);
            fullscreenToggle.isOn = false;
            Screen.fullScreen = false;
            Resolution currentResolution = Screen.currentResolution;
            Screen.SetResolution(currentResolution.width, currentResolution.height, Screen.fullScreen);
            //resolutionDropdown.value = resolutions.Length;
            GraphicsApply();
        }

    }
    public IEnumerator ConfirmationBox()
    {
        confirmationPrompt.SetActive(true);
        SaveLoad.instance.SavePrefs();
        yield return new WaitForSeconds(2);
        confirmationPrompt.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {

    }

}
