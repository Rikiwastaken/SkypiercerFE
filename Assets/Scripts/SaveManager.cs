using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static DataScript;
using static UnitScript;

public class SaveManager : MonoBehaviour
{

    public static SaveManager instance;

    public string versionID;

    public int activeSlot;

    public int currentchapter;
    public int maxchapterreached;

    [Serializable]
    public class SaveClass
    {
        public string versionID;
        public int slot;
        public int chapter;
        public int MaxChapterReached;
        public int SkillCoins;
        public bool inworldmap;
        public List<CharacterSaveInfo> PlayableCharacterList;
        public Inventory PlayerInventory;
        public List<Bonds> BondList;
        public List<ChapterFlags> ChapterFlagsList;
        public List<ChapterFlags> SideStoryFlagsList;
        public float secondselapsed;
        public bool inCamp;
        public List<int> completedSideStories;
        public List<int> SkillsAlreadySeenInShop;
        public List<bool> CampDialoguesSeen;
        public List<int> PreviouslyDeployed;
        public bool FixedGrowth;
        public bool Permadeath;
    }

    [Serializable]

    public class CharacterSaveInfo
    {
        public int ID;
        public int level;
        public int exp;
        public BaseStats Stats;
        public List<int> equipedskills;
        public List<WeaponMastery> WeaponMasteryList;
        public bool unlocked;
        public bool Permadied;
        public string battalion;
        public int previousequipedweapon;
        public int previousTelekinesis;
        public int numberofUnitKilled;
        public bool secondskillUnlocked;
        public int UnitSkillLevel;
        public int SecondSkillLevel;
    }

    [Serializable]
    public class ChapterFlags
    {
        public List<bool> copyflags;
        public List<bool> talkflags;
    }

    [Serializable]
    public class OptionsClass
    {
        public string versionID;
        public float musicvolume;
        public float SEVolume;
        public bool Fullscreen;
        public bool BattleAnimations;
        public int ResolutionID = 7;
        public int Difficultypreset = 1; // -1: custom, 0: easy, 1: normal, 2: Hard
        public DifficultyOptionsClass _DifficultyOptionsClass;
    }

    [Serializable]
    public class DifficultyOptionsClass
    {
        public float EnemyHPmultiplier = 1.0f; // HP multiplier added when creating units (done)
        public float EnemyStatBonus = 0.0f; // Bonus applied to each stat (multiplied by chapter ID); (done)
        public float EnemyGrowthMultiplier = 1.0f; // Multiplier applied to enemy growth; (done)
        public float EnemyDmgmultiplier = 1.0f; // Enemy damage multiplier (done)
        public float AllyHPmultiplier = 1.0f;  // HP multiplier added when creating units (done)
        public float AllyDmgmultiplier = 1.0f; // Ally damage multiplier (done)
        public float ExpMultiplier = 1.0f; // Exp multiplier (done)
        public int AffinityMultiplier = 1; // Increases Affinity gained (done)
        public int BladeExpMultiplier = 1; // Increases Bladed exp gained
        public int SkillCoinMultiplier = 1; // Increases Skill Coin gained when levelling up (done)
    }

    [SerializeField] private int numberofslots;

    public List<SaveClass> SaveClasses;

    [SerializeField] private float secondselapsed;

    [SerializeField] private SaveClass DefaultSave;

    public OptionsClass Options;


    public List<bool> CampDialoguesSeen = new List<bool>();
    public List<int> PreviouslyDeployed = new List<int>();

    public List<Vector2> Resolutions = new List<Vector2>();

    public DifficultyOptionsClass EasyPreset;
    public DifficultyOptionsClass HardPreset;
    public DifficultyOptionsClass MinForEachStat;
    public DifficultyOptionsClass MaxForEachStat;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        LoadOptions();
        SaveOptions();
        DefaultSave.slot = -1;
        DefaultSave.versionID = versionID;
        DefaultSave.chapter = 0;
        DefaultSave.PlayableCharacterList = CreateCharacterSaveList(DataScript.instance.PlayableCharacterList);
        DefaultSave.PlayerInventory = DataScript.instance.PlayerInventory;
        DefaultSave.BondList = DataScript.instance.BondsList;
        DefaultSave.secondselapsed = 0;
        FMODEventManager.instance.ChangeVolume();
    }

    private void FixedUpdate()
    {
        string activescenename = SceneManager.GetActiveScene().name;
        if (activescenename != "MainMenu" && activescenename != "FirstScene" && activescenename != "LoadingScene")
        {
            secondselapsed += Time.fixedDeltaTime;
        }
        if (currentchapter > maxchapterreached)
        {
            maxchapterreached = currentchapter;
        }

    }

    public List<CharacterSaveInfo> CreateCharacterSaveList(List<Character> Characters)
    {
        List<CharacterSaveInfo> returnlist = new List<CharacterSaveInfo>();
        foreach (Character character in Characters)
        {
            CharacterSaveInfo characterSaveInfo = new CharacterSaveInfo()
            {
                ID = character.ID,
                level = character.level,
                exp = character.experience,
                Stats = character.stats,
                equipedskills = character.EquipedSkills,
                WeaponMasteryList = character.Masteries,
                unlocked = character.playableStats.unlocked,
                battalion = character.playableStats.battalion,
                previousequipedweapon = character.previouslyequipedweaponID,
                previousTelekinesis = character.previousTelekinesis,
                numberofUnitKilled = character.totalenemieskilled,
                secondskillUnlocked = character.SecondSkillUnlocked,
                UnitSkillLevel = character.UnitSkillLevel,
                SecondSkillLevel = character.SecondSkillLevel,
                Permadied = character.PermaDied,
            };
            returnlist.Add(characterSaveInfo);
        }
        return returnlist;
    }

    public void ApplyCharacterSaves(List<Character> Characters, List<CharacterSaveInfo> CharacterSave)
    {
        List<CharacterSaveInfo> returnlist = new List<CharacterSaveInfo>();
        foreach (Character character in Characters)
        {
            foreach (CharacterSaveInfo CharaSave in CharacterSave)
            {
                if (character.ID == CharaSave.ID)
                {
                    character.level = CharaSave.level;
                    character.experience = CharaSave.exp;
                    character.stats = CharaSave.Stats;
                    character.EquipedSkills = CharaSave.equipedskills;
                    character.Masteries = CharaSave.WeaponMasteryList;
                    character.playableStats.unlocked = CharaSave.unlocked;
                    character.playableStats.battalion = CharaSave.battalion;
                    character.previouslyequipedweaponID = CharaSave.previousequipedweapon;
                    character.previousTelekinesis = CharaSave.previousTelekinesis;
                    character.totalenemieskilled = CharaSave.numberofUnitKilled;
                    character.SecondSkillUnlocked = CharaSave.secondskillUnlocked;
                    character.UnitSkillLevel = CharaSave.UnitSkillLevel;
                    character.SecondSkillLevel = CharaSave.SecondSkillLevel;
                    character.PermaDied = CharaSave.Permadied;
                }
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private List<SaveClass> GetAllSaves()
    {
        List<SaveClass> loadedSaves = new List<SaveClass>();
        string path = Application.persistentDataPath;

        if (!Directory.Exists(path))
        {
            Debug.LogWarning("Dossier de sauvegarde introuvable : " + path);
            return null;
        }

        string[] files = Directory.GetFiles(path, "*.json");

        foreach (string file in files)
        {
            try
            {
                if (file.Contains("options"))
                {
                    continue;
                }
                string json = File.ReadAllText(file);
                SaveClass save = JsonUtility.FromJson<SaveClass>(json);
                if (save != null)
                {
                    loadedSaves.Add(save);
                }
                else
                {
                    Debug.LogWarning($"Impossible to parse : {Path.GetFileName(file)}");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error reading {file} : {e.Message}");
            }
        }
        return loadedSaves;
    }

    private void LoadOptions()
    {
        string path = Application.persistentDataPath;
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
        string fileName = "options.json";
        string fullPath = Path.Combine(path, fileName);

        try
        {
            string json = File.ReadAllText(fullPath);
            if (json != null)
            {
                Options = JsonUtility.FromJson<OptionsClass>(json);

                Screen.SetResolution((int)Resolutions[Options.ResolutionID].x, (int)Resolutions[Options.ResolutionID].y, Options.Fullscreen);
                Screen.fullScreen = Options.Fullscreen;
                switch(Options.Difficultypreset)
                {
                    case 0:
                        Options._DifficultyOptionsClass = EasyPreset;
                        break;
                    case 1:
                        Options._DifficultyOptionsClass = new DifficultyOptionsClass();
                        break;
                    case 2:
                        Options._DifficultyOptionsClass = HardPreset;
                        break;
                }
            }
        }
        catch
        {
            Options = new OptionsClass();
            Options.musicvolume = 1.000001f;
            Options.SEVolume = 1.000001f;
            Options.Fullscreen = Screen.fullScreen;
            Options.BattleAnimations = true;
            Options.ResolutionID = 7;
            Screen.SetResolution((int)Resolutions[Options.ResolutionID].x, (int)Resolutions[Options.ResolutionID].y, Options.Fullscreen);
            Screen.fullScreen = Options.Fullscreen;
        }
    }

    public void SaveOptions()
    {
        if (Options == null)
        {
            Options = new OptionsClass();
        }
        string path = Application.persistentDataPath;
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
        string fileName = "options.json";
        string fullPath = Path.Combine(path, fileName);
        string json = JsonUtility.ToJson(Options, true);

        try
        {
            File.WriteAllText(fullPath, json);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error when saving options : {e.Message}");
        }

        if (FMODEventManager.instance != null)
        {
            FMODEventManager.instance.ChangeVolume();

        }
        Screen.SetResolution((int)Resolutions[Options.ResolutionID].x, (int)Resolutions[Options.ResolutionID].y, Options.Fullscreen);
        Screen.fullScreen = Options.Fullscreen;
    }


    public void InitializeSaveButtons(List<Button> buttons)
    {
        LoadSaves();
        for (int i = 0; i < buttons.Count; i++)
        {
            if (SaveClasses[i] != null)
            {
                SaveClass save = SaveClasses[i];
                int numberofseconds = (int)save.secondselapsed;
                int numberofminutes = (int)save.secondselapsed / 60;
                int numberofhours = numberofminutes / 60;
                numberofminutes = numberofminutes % 60;
                string text = "Slot : " + (i + 1) + "  Time played : " + numberofhours + "h" + numberofminutes + "min";
                if (save.inCamp)
                {
                    text += "\nChapter: " + save.chapter + ", before battle.";
                }
                else if (save.inworldmap)
                {
                    text += "\nChapter: " + save.chapter + ", World Map.";
                }
                else
                {
                    if (save.MaxChapterReached > 1)
                    {
                        text += "\nChapter: " + (save.MaxChapterReached) + ", after battle.";
                    }
                    else
                    {
                        text += "\nPrologue, after battle.";
                    }
                }
                buttons[i].transform.GetComponentInChildren<TextMeshProUGUI>().text = text;
            }
            else
            {
                string text = "Slot : " + (i + 1) + "  Empty";
                buttons[i].transform.GetComponentInChildren<TextMeshProUGUI>().text = text;
            }
        }
    }
    public void LoadSaves()
    {
        List<SaveClass> loadedSaves = GetAllSaves();
        SaveClasses = new List<SaveClass>();
        for (int i = 0; i < numberofslots; i++)
        {
            SaveClasses.Add(null);
        }
        foreach (SaveClass save in loadedSaves)
        {
            if (save.slot >= 0 && save.slot < numberofslots && save.versionID == versionID)
            {
                SaveClasses[save.slot] = save;
            }
        }
    }

    public void ApplySave(int slot)
    {
        DataScript DS = DataScript.instance;

        if (slot >= 0 && slot < SaveClasses.Count)
        {


            //apply save to datascript

            ApplySaveFromSaveClass(SaveClasses[slot]);


        }
        else if (slot == -1)
        {
            ApplyCharacterSaves(DS.PlayableCharacterList, DefaultSave.PlayableCharacterList);
            DS.PlayerInventory = DefaultSave.PlayerInventory;
            DS.BondsList = DefaultSave.BondList;
            secondselapsed = 0;
            currentchapter = 0;
            maxchapterreached = 0;
            DS.ChapterFlagsList = new List<ChapterFlags>(40);
            foreach (ChapterFlags flag in DS.ChapterFlagsList)
            {
                flag.talkflags = new List<bool>(10);
                flag.copyflags = new List<bool>(10);
            }
            DS.SidestoryFlagList = new List<ChapterFlags>(40);
            foreach (ChapterFlags flag in DS.SidestoryFlagList)
            {
                flag.talkflags = new List<bool>(10);
                flag.copyflags = new List<bool>(10);
            }
            DS.CompletedSideStories = new List<int>();
            DS.SkillCoins = 0;
            DS.SkillsAlreadySeenInShop = new List<int>();
            CampDialoguesSeen = new List<bool>(30);
            PreviouslyDeployed = new List<int>();
            //Fixed growth and permadeath are set through buttons
        }

    }

    public void ApplySaveFromSaveClass(SaveClass Save)
    {
        DataScript DS = DataScript.instance;
        ApplyCharacterSaves(DS.PlayableCharacterList, Save.PlayableCharacterList);



        DS.PlayerInventory = Save.PlayerInventory;
        DS.BondsList = Save.BondList;
        secondselapsed = Save.secondselapsed;
        currentchapter = Save.chapter;
        maxchapterreached = Save.MaxChapterReached;
        DS.ChapterFlagsList = Save.ChapterFlagsList;
        DS.SidestoryFlagList = Save.SideStoryFlagsList;
        DS.SkillCoins = Save.SkillCoins;
        DS.CompletedSideStories = Save.completedSideStories;
        DS.SkillsAlreadySeenInShop = Save.SkillsAlreadySeenInShop;
        CampDialoguesSeen = Save.CampDialoguesSeen;
        PreviouslyDeployed = Save.PreviouslyDeployed;
        DS.FixedGrowth = Save.FixedGrowth;
        DS.Permadeath = Save.Permadeath;
    }

    public void SaveCurrentSlot(int chapter = 0)
    {
        DataScript DS = DataScript.instance;
        currentchapter = chapter;
        bool inCamp = false;
        bool inworldmap = false;
        string scenename = SceneManager.GetActiveScene().name;

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            if (SceneManager.GetSceneAt(i).name == "Prologue" || SceneManager.GetSceneAt(i).name.Contains("Chapter"))
            {
                scenename = SceneManager.GetSceneAt(i).name;
                break;
            }
        }

        if (scenename.Contains("Chapter"))
        {
            scenename = scenename.Replace("Chapter", "");
            currentchapter = int.Parse(scenename) + 1;
            DS.UpdatePlayableUnits();
        }
        if (scenename.Contains("Prologue"))
        {
            currentchapter = 1;
            DataScript.instance.UpdatePlayableUnits();
        }
        if (scenename.Contains("Camp"))
        {
            inCamp = true;
        }
        if (scenename.Contains("WorldMap"))
        {
            inworldmap = true;
        }



        SaveClass save = GenerateSaveClassFromGameState(inCamp, inworldmap);

        string json = JsonUtility.ToJson(save, true);

        string path = Application.persistentDataPath;
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        string fileName = $"{activeSlot}_{versionID}.json";
        string fullPath = Path.Combine(path, fileName);


        try
        {
            File.WriteAllText(fullPath, json);

        }
        catch (System.Exception e)
        {
            Debug.LogError($"Erreur lors de la sauvegarde : {e.Message}");
        }
    }

    public SaveClass GenerateSaveClassFromGameState(bool inCamp, bool inworldmap)
    {
        DataScript DS = DataScript.instance;
        SaveClass save = new SaveClass
        {
            versionID = versionID,
            slot = activeSlot,
            chapter = currentchapter,
            PlayableCharacterList = CreateCharacterSaveList(DS.PlayableCharacterList),
            PlayerInventory = DS.PlayerInventory,
            secondselapsed = secondselapsed,
            inCamp = inCamp,
            inworldmap = inworldmap,
            MaxChapterReached = maxchapterreached,
            BondList = DS.BondsList,
            ChapterFlagsList = DS.ChapterFlagsList,
            SideStoryFlagsList = DS.SidestoryFlagList,
            SkillCoins = DS.SkillCoins,
            completedSideStories = DS.CompletedSideStories,
            SkillsAlreadySeenInShop = DS.SkillsAlreadySeenInShop,
            CampDialoguesSeen = CampDialoguesSeen,
            PreviouslyDeployed = PreviouslyDeployed,
            FixedGrowth = DS.FixedGrowth,
            Permadeath = DS.Permadeath,
        };

        return save;
    }
}
