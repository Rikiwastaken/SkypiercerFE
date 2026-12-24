using Unity.Cinemachine;
using UnityEngine;
using static CalculationToolsScript;

public class StoryPointScript : MonoBehaviour
{

    [SerializeField] private GameObject ChapterChangeVisuals;


    public int chapterID;

    public bool isSideStory;

    public int minchapterforSideStory;

    private CinemachineCamera Cam;

    [SerializeField] private Material MainStoryMat;
    [SerializeField] private Material SideStoryMat;

    private void Start()
    {
        Cam = GetComponentInChildren<CinemachineCamera>();
        if (isSideStory)
        {
            ChangeMaterialInGOHierarchy(ChapterChangeVisuals, SideStoryMat);
            if (DataScript.instance.GetComponent<SaveManager>().maxchapterreached < minchapterforSideStory)
            {

                ChapterChangeVisuals.SetActive(false);
                GetComponent<BoxCollider>().isTrigger = false;

            }
        }
        else
        {
            ChangeMaterialInGOHierarchy(ChapterChangeVisuals, MainStoryMat);
            if (DataScript.instance.GetComponent<SaveManager>().maxchapterreached < chapterID)
            {

                ChapterChangeVisuals.SetActive(false);
                GetComponent<BoxCollider>().isTrigger = false;
            }
        }

    }

    public void StartCamMovement()
    {
        Cam.Priority = 100;
        ChapterChangeVisuals.SetActive(false);
    }


}
