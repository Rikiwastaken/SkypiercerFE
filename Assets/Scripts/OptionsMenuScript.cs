using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OptionsMenuScript : MonoBehaviour
{
    [SerializeField] private GameObject MainCanvas;
    [Header("System Options")]
    [Space]
    [SerializeField]private GameObject SystemCanvas;
    [SerializeField] private Button MusicMain;
    [SerializeField] private Button MusicLess;
    [SerializeField] private Button MusicMore;

    [SerializeField] private Button SEMain;
    [SerializeField] private Button SELess;
    [SerializeField] private Button SEMore;

    [SerializeField] private Button ResMain;
    [SerializeField] private Button ResLess;
    [SerializeField] private Button ResMore;

    [SerializeField] private TextMeshProUGUI fullscreentext;

    [SerializeField] private TextMeshProUGUI BattleAnimations;

    private SaveManager SaveManager;

    [SerializeField] private TextMeshProUGUI musictext;
    [SerializeField] private TextMeshProUGUI SEtext;

    [SerializeField] private TextMeshProUGUI ResText;

    [SerializeField] private ButtonSoundScript ButtonSoundScript;
    
    [Space]
    [Header("Difficulty Options")]
    [Space]
    [SerializeField] private GameObject DifficultyCanvas;
    [SerializeField] private List<OptionDifficultyButton> DifficultyButtonScripts;
    private List<Button> DifficultyButtons;
    [SerializeField] private GameObject LowerPresetButton;
    [SerializeField] private GameObject IncreasePresetButton;
    [SerializeField] private GameObject PresetButton;
    [SerializeField] private TextMeshProUGUI PresetText;


    private void Start()
    {
        
        SaveManager = SaveManager.instance;

        InitializeButtons();

        if (SaveManager.Options.Fullscreen)
        {
            fullscreentext.text = "Fullscreen : On";
        }
        else
        {
            fullscreentext.text = "Fullscreen : Off";
        }
        if (SaveManager.Options.BattleAnimations)
        {
            BattleAnimations.text = "Battle Animations : On";
        }
        else
        {
            BattleAnimations.text = "Battle Animations : Off";
        }


        musictext.text = "Music : " + (int)(SaveManager.Options.musicvolume * 100);
        SEtext.text = "Sound : " + (int)(SaveManager.Options.SEVolume * 100);
        ResText.text = "Resolution : " + (int)(SaveManager.Resolutions[SaveManager.Options.ResolutionID].x) + "x" + (int)(SaveManager.Resolutions[SaveManager.Options.ResolutionID].y);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        GameObject currentSelected = EventSystem.current.currentSelectedGameObject;
        if(SystemCanvas.gameObject.activeSelf)
        {
            ManageMusicVol(currentSelected);
            ManageSEVol(currentSelected);
            ManageResolution(currentSelected);
        }
        else if(DifficultyCanvas.gameObject.activeSelf)
        {
            if(currentSelected==LowerPresetButton)
            {
                ChangeDifficultyPreset(SaveManager.Options.Difficultypreset - 1);
                EventSystem.current.SetSelectedGameObject(PresetButton);
                SaveManager.SaveOptions();
            }
            else if(currentSelected == IncreasePresetButton)
            {
                ChangeDifficultyPreset(SaveManager.Options.Difficultypreset + 1);
                EventSystem.current.SetSelectedGameObject(PresetButton);
                SaveManager.SaveOptions();
            }
            ChangePresetWithButtons(currentSelected);
        }
    }

    private void ManageMusicVol(GameObject selected)
    {
        if (selected == MusicLess.gameObject)
        {

            EventSystem.current.SetSelectedGameObject(MusicMain.gameObject);
            SaveManager.Options.musicvolume -= 0.1f;
            if (SaveManager.Options.musicvolume < 0.000001f)
            {
                SaveManager.Options.musicvolume = 0.000001f;
            }
            SaveManager.SaveOptions();
        }
        if (selected == MusicMore.gameObject)
        {

            EventSystem.current.SetSelectedGameObject(MusicMain.gameObject);
            SaveManager.Options.musicvolume += 0.1f;
            if (SaveManager.Options.musicvolume > 2.000001f)
            {
                SaveManager.Options.musicvolume = 2.000001f;
            }
            SaveManager.SaveOptions();
        }
        musictext.text = "Music : " + (int)(SaveManager.Options.musicvolume * 100);
    }

    private void ManageSEVol(GameObject selected)
    {
        if (selected == SELess.gameObject)
        {

            EventSystem.current.SetSelectedGameObject(SEMain.gameObject);
            SaveManager.Options.SEVolume -= 0.1f;
            if (SaveManager.Options.SEVolume < 0.000001f)
            {
                SaveManager.Options.SEVolume = 0.000001f;
            }
            SaveManager.SaveOptions();
            ButtonSoundScript.PlayButtonSFX();
        }
        if (selected == SEMore.gameObject)
        {

            EventSystem.current.SetSelectedGameObject(SEMain.gameObject);
            SaveManager.Options.SEVolume += 0.1f;
            if (SaveManager.Options.SEVolume > 2.000001f)
            {
                SaveManager.Options.SEVolume = 2.000001f;
            }
            SaveManager.SaveOptions();
            ButtonSoundScript.PlayButtonSFX();
        }
        SEtext.text = "Sound : " + (int)(SaveManager.Options.SEVolume * 100);
    }

    private void ManageResolution(GameObject selected)
    {
        if (selected == ResLess.gameObject)
        {

            EventSystem.current.SetSelectedGameObject(ResMain.gameObject);
            SaveManager.Options.ResolutionID--;
            if (SaveManager.Options.ResolutionID < 0)
            {
                SaveManager.Options.ResolutionID = 0;
            }
            SaveManager.SaveOptions();
        }
        if (selected == ResMore.gameObject)
        {

            EventSystem.current.SetSelectedGameObject(ResMain.gameObject);
            SaveManager.Options.ResolutionID++;
            if (SaveManager.Options.ResolutionID >= SaveManager.Resolutions.Count)
            {
                SaveManager.Options.ResolutionID = SaveManager.Resolutions.Count - 1;
            }
            SaveManager.SaveOptions();
        }
        ResText.text = "Resolution : " + (int)(SaveManager.Resolutions[SaveManager.Options.ResolutionID].x) + "x" + (int)(SaveManager.Resolutions[SaveManager.Options.ResolutionID].y);
    }


    public void ToggleFullscreen()
    {
        SaveManager.Options.Fullscreen = !Screen.fullScreen;
        SaveManager.SaveOptions();
        Screen.fullScreen = SaveManager.Options.Fullscreen;
        if (SaveManager.Options.Fullscreen)
        {
            fullscreentext.text = "Fullscreen : On";
        }
        else
        {
            fullscreentext.text = "Fullscreen : Off";
        }
    }

    public void TogglebattleAnimations()
    {
        SaveManager.Options.BattleAnimations = !SaveManager.Options.BattleAnimations;
        SaveManager.SaveOptions();
        if (SaveManager.Options.BattleAnimations)
        {
            BattleAnimations.text = "Battle Animations : On";
        }
        else
        {
            BattleAnimations.text = "Battle Animations : Off";
        }
    }
    

    private void ChangeDifficultyPreset(int newpreset)
    {
        if(newpreset<=2 && newpreset >=-1)
        {
            SaveManager.Options.Difficultypreset = newpreset;
            SaveManager.DifficultyOptionsClass newDifficultyOptionsClass = null;
            switch (newpreset)
            {
                case -1:
                    PresetText.text = "Difficulty:\nCustom";
                    newDifficultyOptionsClass = SaveManager.Options._DifficultyOptionsClass;
                    break;
                case 0: // Easy
                    PresetText.text = "Difficulty:\nEasy";
                    newDifficultyOptionsClass = SaveManager.EasyPreset;
                    break;
                case 1: // Normal
                    PresetText.text = "Difficulty:\nNormal";
                    newDifficultyOptionsClass = new SaveManager.DifficultyOptionsClass();
                    break;
                case 2: // Hard
                    PresetText.text = "Difficulty:\nHard";
                    newDifficultyOptionsClass = SaveManager.HardPreset;
                    break;
            }

            SaveManager.Options._DifficultyOptionsClass = newDifficultyOptionsClass;

            ChangeAllDifficultybuttonValues(SaveManager.Options._DifficultyOptionsClass);
            SaveManager.SaveOptions();
        }
        
    }

    private void ChangePresetWithButtons(GameObject CurrentlySelectedButton)
    {
        if(CurrentlySelectedButton==null)
        {
            return;
        }

        for(int i=0;i< DifficultyButtonScripts.Count;i++)
        {
           
            if (CurrentlySelectedButton == DifficultyButtonScripts[i].LowerButton || CurrentlySelectedButton.name== DifficultyButtonScripts[i].LowerButton.name)
            {

                float currentvalue = GetDifficultyValueFromID(i, SaveManager.Options._DifficultyOptionsClass);
                if(currentvalue> DifficultyButtonScripts[i].MinValue)
                {

                    float RounderMultiplier = 10f;
                    if(DifficultyButtonScripts[i].VariationWhenSelected<0.1f)
                    {
                        RounderMultiplier = 100f;
                    }

                    float newvalue = Mathf.Round(Mathf.Max(currentvalue - DifficultyButtonScripts[i].VariationWhenSelected, DifficultyButtonScripts[i].MinValue)* RounderMultiplier) / RounderMultiplier;
                    SetDifficultyValueFromID(i, SaveManager.Options._DifficultyOptionsClass, newvalue);
                    DifficultyButtonScripts[i].UpdateBox(newvalue);
                    SaveManager.Options.Difficultypreset = -1;
                    PresetText.text = "Difficulty:\nCustom";
                    SaveManager.SaveOptions();
                }
                EventSystem.current.SetSelectedGameObject(DifficultyButtonScripts[i].gameObject);
            }
            else if (CurrentlySelectedButton == DifficultyButtonScripts[i].IncreaseButton || CurrentlySelectedButton.name == DifficultyButtonScripts[i].IncreaseButton.name)
            {
                float currentvalue = GetDifficultyValueFromID(i, SaveManager.Options._DifficultyOptionsClass);
                if (currentvalue < DifficultyButtonScripts[i].MaxValue)
                {
                    float RounderMultiplier = 10f;
                    if (DifficultyButtonScripts[i].VariationWhenSelected < 0.1f)
                    {
                        RounderMultiplier = 100f;
                    }
                    float newvalue = Mathf.Round(Mathf.Min(currentvalue + DifficultyButtonScripts[i].VariationWhenSelected, DifficultyButtonScripts[i].MaxValue)* RounderMultiplier) / RounderMultiplier;
                    SetDifficultyValueFromID(i, SaveManager.Options._DifficultyOptionsClass, newvalue);
                    DifficultyButtonScripts[i].UpdateBox(newvalue);
                    SaveManager.Options.Difficultypreset = -1;
                    PresetText.text = "Difficulty:\nCustom";
                    SaveManager.SaveOptions();
                }
                EventSystem.current.SetSelectedGameObject(DifficultyButtonScripts[i].gameObject);
            }

        }
    }

    private void InitializeButtons()
    {
        DifficultyButtons = new List<Button>();

        ChangeDifficultyPreset(SaveManager.Options.Difficultypreset);

        for (int i = 0; i < DifficultyButtonScripts.Count; i++)
        {
            OptionDifficultyButton _OptionDifficultyButton = DifficultyButtonScripts[i];
            DifficultyButtons.Add(_OptionDifficultyButton.GetComponent<Button>());
            float minvalue = GetDifficultyValueFromID(i, SaveManager.MinForEachStat);
            float maxvalue = GetDifficultyValueFromID(i, SaveManager.MaxForEachStat);
            _OptionDifficultyButton.SetUp(minvalue, maxvalue);
            ChangeAllDifficultybuttonValues(SaveManager.Options._DifficultyOptionsClass);
        }
    }

    private void ChangeAllDifficultybuttonValues(SaveManager.DifficultyOptionsClass currentDifficultyOptionsClass)
    {
        for(int i=0;i< DifficultyButtonScripts.Count;i++)
        {
            DifficultyButtonScripts[i].UpdateBox(GetDifficultyValueFromID(i, currentDifficultyOptionsClass));
        }
    }

    //Redo this system better, this sucks ass
    //The IDs here corresponds to the buttons position in the list
    private float GetDifficultyValueFromID(int ID, SaveManager.DifficultyOptionsClass currentDifficultyOptionsClass)
    {
        switch(ID)
        {
            case 0:
                return currentDifficultyOptionsClass.EnemyHPmultiplier;
            case 1:
                return currentDifficultyOptionsClass.EnemyDmgmultiplier;
            case 2:
                return currentDifficultyOptionsClass.EnemyGrowthMultiplier;
            case 3:
                return currentDifficultyOptionsClass.EnemyStatBonus;
            case 4:
                return currentDifficultyOptionsClass.AllyHPmultiplier;
            case 5:
                return currentDifficultyOptionsClass.AllyDmgmultiplier;
            case 6:
                return currentDifficultyOptionsClass.ExpMultiplier;
            case 7:
                return currentDifficultyOptionsClass.BladeExpMultiplier;
            case 8:
                return currentDifficultyOptionsClass.AffinityMultiplier;
            case 9:
                return currentDifficultyOptionsClass.SkillCoinMultiplier;
            
        }
        return 0;
    }

    private void SetDifficultyValueFromID(int ID, SaveManager.DifficultyOptionsClass currentDifficultyOptionsClass, float newvalue)
    {
        switch (ID)
        {
            case 0:
                 currentDifficultyOptionsClass.EnemyHPmultiplier = newvalue;
                break;
            case 1:
                currentDifficultyOptionsClass.EnemyDmgmultiplier = newvalue;
                break;
            case 2:
                currentDifficultyOptionsClass.EnemyGrowthMultiplier = newvalue;
                break;
            case 3:
                currentDifficultyOptionsClass.EnemyStatBonus = newvalue;
                break;
            case 4:
                currentDifficultyOptionsClass.AllyHPmultiplier = newvalue;
                break;
            case 5:
                currentDifficultyOptionsClass.AllyDmgmultiplier = newvalue;
                break;
            case 6:
                currentDifficultyOptionsClass.ExpMultiplier = newvalue;
                break;
            case 7:
                currentDifficultyOptionsClass.BladeExpMultiplier = (int)newvalue;
                break;
            case 8:
                currentDifficultyOptionsClass.AffinityMultiplier = (int)newvalue;
                break;
            case 9:
                currentDifficultyOptionsClass.SkillCoinMultiplier = (int)newvalue;
                break;

        }
    }

    public void ActivateDifficultyCanvas()
    {
        string scenename = SceneManager.GetActiveScene().name.ToLower();
        if (scenename.Contains("chapter") || scenename.Contains("sidestory") || scenename.Contains("prologue"))
        {
            return;
        }
        DifficultyCanvas.SetActive(true);
        EventSystem.current.SetSelectedGameObject(DifficultyCanvas.transform.GetChild(0).gameObject);
        MainCanvas.SetActive(false);
    }

}
