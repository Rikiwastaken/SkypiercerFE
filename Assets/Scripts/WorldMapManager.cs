using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class WorldMapManager : MonoBehaviour
{

    public static WorldMapManager Instance;

    public StoryPointScript selectedStoryPoint;


    public List<string> chapternames;
    public List<string> SideStoryNames;

    [SerializeField] private GameObject ChapterUI;
    [SerializeField] private TextMeshProUGUI chaptertext;
    [SerializeField] private TextMeshProUGUI chapterNametext;
    [SerializeField] private TextMeshProUGUI chapterlvl;

    private Vector3 initialPosition;

    [SerializeField] private float displacementpersecond;

    [SerializeField] private float maxx;

    [SerializeField] private GameObject Character;

    [SerializeField] private Transform StoryPointTrsfrm;



    private int faststravelmenudelay;

    private float TimeSinceChapterWasSelected;

    private InputAction _ActivateAction;
    private InputAction _MoveAction;
    private InputAction _CancelAction;
    private InputAction _TelekinesisAction;
    private InputAction _ShowDetailsAction;
    private InputAction _CamAction;

    [SerializeField] private Transform StoryPoints;

    [SerializeField] private Transform SideStoryPoints;

    [SerializeField] private float mindistforstorypoints;

    [Header("Fast Travel")]
    public GameObject FastTravelMenu;
    [SerializeField] private Transform FastTravelMenuButtons;
    [SerializeField] private List<int> FastTravelMenuIDList;
    private bool MainMissionsSelected = true;
    [SerializeField] private GameObject MainMissionBG;
    [SerializeField] private GameObject SideMissionBG;
    [SerializeField] private Transform SideStoryTransform;
    private List<int> accessibleSideStories;
    [SerializeField] private List<GameObject> ButtonNewImages;

    private Camera cam;

    private Coroutine MoveCameraCoroutine;
    [SerializeField] private Volume CamMapChoiceVolume;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = FindAnyObjectByType<Camera>();
        initialPosition = ChapterUI.transform.localPosition;
        _ActivateAction = InputSystem.actions.FindAction("Validate");
        _CancelAction = InputSystem.actions.FindAction("Cancel");
        _MoveAction = InputSystem.actions.FindAction("Movement");
        _TelekinesisAction = InputSystem.actions.FindAction("TelekinesisToggle");
        _ShowDetailsAction = InputSystem.actions.FindAction("ShowDetails");
        _CamAction = InputSystem.actions.FindAction("MoveCam");
        int maxchapter = DataScript.instance.GetComponent<SaveManager>().maxchapterreached;

        if (maxchapter == 0)
        {
            Character.GetComponent<worldmapController>().MoveTo(StoryPointTrsfrm.GetChild(0).position);
        }
        else
        {
            foreach (Transform child in StoryPointTrsfrm)
            {
                if (maxchapter - 1 == child.GetComponent<StoryPointScript>().chapterID)
                {
                    Character.GetComponent<worldmapController>().MoveTo(child.position);
                }
            }
        }
        CalculateAccessibleSidestories();

    }


    // Update is called once per frame
    void Update()
    {
        DetectNearestStoryPoint();
        if (selectedStoryPoint != null)
        {

            TimeSinceChapterWasSelected += Time.deltaTime;

            string chaptertxt = "";
            if (selectedStoryPoint.isSideStory)
            {
                if (!ChapterUI.activeSelf)
                {
                    ChapterUI.SetActive(true);
                }
                chapterNametext.text = "Sidestory " + (selectedStoryPoint.chapterID + 1) + " : ";
                int averagelvl = 0;

                foreach (DataScript.SkillPerMap mapinfo in DataScript.instance.skillsPerMap)
                {
                    if (mapinfo.SideStoryID == selectedStoryPoint.chapterID)
                    {
                        averagelvl = mapinfo.averagelevel;
                    }
                }
                chapterlvl.text = "Lvl: " + averagelvl;
                chaptertext.text = SideStoryNames[selectedStoryPoint.chapterID];
            }
            else if (selectedStoryPoint.chapterID <= SaveManager.instance.maxchapterreached)
            {
                if (!ChapterUI.activeSelf)
                {
                    ChapterUI.SetActive(true);
                }
                if (selectedStoryPoint.chapterID == 0)
                {
                    chaptertxt = "Prologue : ";
                }
                else
                {
                    chaptertxt = "Chapter " + selectedStoryPoint.chapterID + " : ";
                }

                chapterNametext.text = chaptertxt;
                int averagelvl = 0;

                foreach (DataScript.SkillPerMap mapinfo in DataScript.instance.skillsPerMap)
                {
                    if (mapinfo.mapID == selectedStoryPoint.chapterID)
                    {
                        averagelvl = mapinfo.averagelevel;
                    }
                }
                chapterlvl.text = "Lvl: " + averagelvl;
                chaptertext.text = chapternames[selectedStoryPoint.chapterID];
            }

            if (ChapterUI.activeSelf)
            {
                if (ChapterUI.transform.localPosition.x < maxx)
                {
                    ChapterUI.transform.localPosition += new Vector3(displacementpersecond * Time.deltaTime, 0f, 0f);
                }
                else
                {
                    ChapterUI.transform.localPosition = new Vector3(maxx, ChapterUI.transform.localPosition.y, ChapterUI.transform.localPosition.z);
                }

                if (_ActivateAction.WasPressedThisFrame() && TimeSinceChapterWasSelected > 0.5f)
                {

                    if (MoveCameraCoroutine == null)
                    {
                        MoveCameraCoroutine = StartCoroutine(LoadMapCamMovmentCoroutine());
                    }
                }
            }




        }
        else
        {
            TimeSinceChapterWasSelected = 0f;
            if (ChapterUI.transform.localPosition.x > initialPosition.x)
            {
                ChapterUI.transform.localPosition -= new Vector3(displacementpersecond * Time.deltaTime * 3f, 0f, 0f);
            }
            else
            {
                ChapterUI.transform.localPosition = initialPosition;
                if (ChapterUI.activeSelf)
                {
                    ChapterUI.SetActive(false);
                }
            }
        }

        if (_TelekinesisAction.WasPressedThisFrame())
        {
            SceneLoader.instance.LoadScene("Camp");
        }

        if (faststravelmenudelay > 0)
        {
            faststravelmenudelay--;
        }

        if (FastTravelMenu.activeSelf)
        {

            Vector2 MoveValue = _MoveAction.ReadValue<Vector2>();
            Vector2 CamValue = _CamAction.ReadValue<Vector2>();


            if (EventSystem.current.currentSelectedGameObject == null)
            {
                EventSystem.current.SetSelectedGameObject(FastTravelMenuButtons.GetChild(0).gameObject);
            }
            TimeSinceChapterWasSelected = 0f;

            if ((MoveValue.x > 0 || CamValue.x > 0) && MainMissionsSelected)
            {
                MainMissionsSelected = false;
                InitializeFastTravelList();
            }
            else if ((MoveValue.x < 0 || CamValue.x < 0) && !MainMissionsSelected)
            {
                MainMissionsSelected = true;
                InitializeFastTravelList();
            }



            if (faststravelmenudelay <= 0)
            {

                if ((MoveValue.y > 0f || CamValue.y > 0f) && (_MoveAction.WasPerformedThisFrame() || _CamAction.WasPerformedThisFrame()) && EventSystem.current.currentSelectedGameObject == FastTravelMenuButtons.GetChild(0).gameObject)
                {
                    IncreaseList();
                    faststravelmenudelay = (int)(0.1f / Time.deltaTime);
                }
                if ((MoveValue.y < 0f || CamValue.y < 0f) && (_MoveAction.WasPerformedThisFrame() || _CamAction.WasPerformedThisFrame()) && EventSystem.current.currentSelectedGameObject == FastTravelMenuButtons.GetChild(FastTravelMenuButtons.transform.childCount - 1).gameObject)
                {

                    DecreaseList();
                    faststravelmenudelay = (int)(0.1f / Time.deltaTime);
                }
            }

            if (_CancelAction.IsPressed())
            {
                FastTravelMenu.SetActive(false);
            }

            if (MainMissionsSelected)
            {
                if (!MainMissionBG.activeSelf)
                {
                    MainMissionBG.SetActive(true);
                }
                if (SideMissionBG.activeSelf)
                {
                    SideMissionBG.SetActive(false);
                }
            }
            else
            {
                if (MainMissionBG.activeSelf)
                {
                    MainMissionBG.SetActive(false);
                }
                if (!SideMissionBG.activeSelf)
                {
                    SideMissionBG.SetActive(true);
                }
            }

        }
        else
        {
            if (_ShowDetailsAction.WasPressedThisFrame())
            {
                InitializeFastTravelList();
            }
        }


    }


    private void LoadMap()
    {
        string scenename = "";
        if (selectedStoryPoint.isSideStory)
        {
            scenename = "SideStory" + (selectedStoryPoint.chapterID + 1);
        }
        else
        {
            if (selectedStoryPoint.chapterID == 0)
            {
                scenename = "Prologue";
            }
            else
            {
                scenename = "Chapter" + selectedStoryPoint.chapterID;
            }
        }

        if (!selectedStoryPoint.isSideStory && selectedStoryPoint.chapterID == 12)
        {
            SceneLoader.instance.LoadScene("CutsceneScene", 2); //load cutscene 2
        }
        else if (!selectedStoryPoint.isSideStory && selectedStoryPoint.chapterID == 13)
        {
            SceneLoader.instance.LoadScene("CutsceneScene", 7); //load cutscene 7
        }
        else if (!selectedStoryPoint.isSideStory && selectedStoryPoint.chapterID == 14)
        {
            SceneLoader.instance.LoadScene("CutsceneScene", 10); //load cutscene 10
        }

        else if (!selectedStoryPoint.isSideStory && selectedStoryPoint.chapterID == 16)
        {
            SceneLoader.instance.LoadScene("CutsceneScene", 13); //load cutscene 13
        }
        else if (!selectedStoryPoint.isSideStory && selectedStoryPoint.chapterID == 17)
        {
            SceneLoader.instance.LoadScene("CutsceneScene", 14); //load cutscene 14
        }
        else
        {
            SceneLoader.instance.LoadScene(scenename);
        }
    }

    private IEnumerator LoadMapCamMovmentCoroutine()
    {
        if (selectedStoryPoint != null)
        {


            float TimeElapsed = 0f;
            float BlendTime = cam.GetComponent<CinemachineBrain>().DefaultBlend.Time;
            float TimeBeforeLoading = BlendTime + 0.5f;
            selectedStoryPoint.StartCamMovement();


            while (TimeElapsed < TimeBeforeLoading)
            {
                if (TimeElapsed > BlendTime)
                {
                    float VolumeRatio = (TimeElapsed - BlendTime) / 0.5f;
                    CamMapChoiceVolume.weight = VolumeRatio;
                }

                TimeElapsed += Time.deltaTime;
                yield return null;
            }
            LoadMap();
        }
        MoveCameraCoroutine = null;
    }

    private void CalculateAccessibleSidestories()
    {
        int maxchapterreached = DataScript.instance.GetComponent<SaveManager>().maxchapterreached;
        accessibleSideStories = new List<int>();
        foreach (Transform child in SideStoryTransform.transform)
        {
            if (child.GetComponent<StoryPointScript>().minchapterforSideStory <= maxchapterreached)
            {
                accessibleSideStories.Add(child.GetComponent<StoryPointScript>().chapterID);
            }
        }
    }

    private void DetectNearestStoryPoint()
    {
        Vector3 Characterpos = Character.transform.position;
        Transform closest = null;
        float mindist = 99999;

        foreach (Transform child in StoryPoints)
        {
            if (Vector3.Distance(child.position, Characterpos) < mindist)
            {
                closest = child;
                mindist = Vector3.Distance(child.position, Characterpos);
            }
        }

        foreach (Transform child in SideStoryPoints)
        {
            if (Vector3.Distance(child.position, Characterpos) < mindist)
            {
                closest = child;
                mindist = Vector3.Distance(child.position, Characterpos);
            }
        }

        if (closest != null && mindist <= mindistforstorypoints)
        {
            selectedStoryPoint = closest.GetComponent<StoryPointScript>();
        }
        else
        {
            selectedStoryPoint = null;
        }

    }

    public void InitializeFastTravelList()
    {

        FastTravelMenu.SetActive(true);
        int maxchapterreached = DataScript.instance.GetComponent<SaveManager>().maxchapterreached;
        if (MainMissionsSelected)
        {
            FastTravelMenuIDList = new List<int>();

            for (int i = 0; i < FastTravelMenuButtons.childCount; i++)
            {
                if (i <= maxchapterreached)
                {
                    FastTravelMenuIDList.Add(i);
                    FastTravelMenuButtons.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text = chapternames[i];
                }
                else
                {
                    FastTravelMenuIDList.Add(-1);
                    FastTravelMenuButtons.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text = "";
                }

            }

            foreach (GameObject Image in ButtonNewImages)
            {
                if (Image.activeSelf)
                {
                    Image.SetActive(false);
                }
            }

            FastTravelMenuButtons.GetChild(0).GetComponent<Button>().Select();
        }
        else
        {
            FastTravelMenuIDList = new List<int>();

            for (int i = 0; i < FastTravelMenuButtons.childCount; i++)
            {

                if (i < accessibleSideStories.Count)
                {
                    int SideStoryID = accessibleSideStories[i];

                    FastTravelMenuIDList.Add(accessibleSideStories[i]);
                    FastTravelMenuButtons.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text = SideStoryNames[SideStoryID];
                    if (!DataScript.instance.CompletedSideStories.Contains(SideStoryID))
                    {
                        if (!ButtonNewImages[i].activeSelf)
                        {
                            ButtonNewImages[i].SetActive(true);
                        }

                    }
                    else
                    {
                        if (ButtonNewImages[i].activeSelf)
                        {
                            ButtonNewImages[i].SetActive(false);
                        }
                    }
                }
                else
                {
                    FastTravelMenuIDList.Add(-1);
                    FastTravelMenuButtons.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text = "";
                    if (ButtonNewImages[i].activeSelf)
                    {
                        ButtonNewImages[i].SetActive(false);
                    }
                }

            }

            FastTravelMenuButtons.GetChild(0).GetComponent<Button>().Select();
        }


    }

    private void IncreaseList()
    {

        if (FastTravelMenuIDList[0] > 0)
        {
            for (int i = 0; i < FastTravelMenuIDList.Count; i++)
            {
                if (FastTravelMenuIDList[i] > 0)
                {
                    FastTravelMenuIDList[i]--;
                    FastTravelMenuButtons.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text = chapternames[FastTravelMenuIDList[i]];
                }
            }
        }



    }

    private void DecreaseList()
    {

        if (FastTravelMenuIDList[FastTravelMenuIDList.Count - 1] < DataScript.instance.GetComponent<SaveManager>().maxchapterreached && FastTravelMenuIDList[FastTravelMenuIDList.Count - 1] >= 0)
        {
            for (int i = 0; i < FastTravelMenuIDList.Count; i++)
            {
                if (FastTravelMenuIDList[i] >= 0)
                {
                    FastTravelMenuIDList[i]++;
                    FastTravelMenuButtons.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text = chapternames[FastTravelMenuIDList[i]];
                }
            }
        }
    }

    public void ConfirmFastTravel(int ID)
    {
        if (FastTravelMenuIDList[ID] >= 0)
        {
            FastTravelMenu.gameObject.SetActive(false);
            if (MainMissionsSelected)
            {
                worldmapController.instance.MoveTo(StoryPointTrsfrm.GetChild(FastTravelMenuIDList[ID]).position);
            }
            else
            {
                worldmapController.instance.MoveTo(SideStoryTransform.GetChild(FastTravelMenuIDList[ID]).position);
            }

        }

    }

}
