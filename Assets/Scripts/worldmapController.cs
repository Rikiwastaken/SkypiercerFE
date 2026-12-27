
using FMODUnity;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class worldmapController : MonoBehaviour
{
    public static worldmapController instance;

    [SerializeField] private CinemachineCamera cam;

    [SerializeField] private Transform CamHolder;

    [SerializeField] private float cammovepersec;

    private CharacterController CC;

    [SerializeField] private float speed;

    [SerializeField] private Transform playermodel;

    private Vector3 forwardtarget = new Vector3(0, 0, 1);

    private Vector3 targetcamrotation;

    public int isshippingCounter = -1;
    [SerializeField] private float waterwheelrotationpersecond;
    [SerializeField] private Transform Waterwheel;
    [SerializeField] private int minchapterforship;

    [SerializeField] private GameObject ShipModel;
    [SerializeField] private GameObject HumanModel;

    [SerializeField] private float gravValue;

    private InputAction _MoveAction;
    private InputAction _MoveCamAction;
    [SerializeField] private GameObject WaterBlocker;



    [SerializeField] private StudioEventEmitter _MusicEventEmiter;

    private float fonduvalue = 1f;


    private void Awake()
    {
        instance = this;
    }

    [SerializeField] private List<string> collidingtags = new List<string>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CC = GetComponent<CharacterController>();
        playermodel.GetComponent<Animator>().SetBool("WorldMap", true);

        _MoveAction = InputSystem.actions.FindAction("Movement");
        _MoveCamAction = InputSystem.actions.FindAction("MoveCam");
        if (DataScript.instance != null && DataScript.instance.GetComponent<SaveManager>().maxchapterreached >= minchapterforship)
        {
            WaterBlocker.SetActive(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        string othertag = other.gameObject.tag;
        if (!collidingtags.Contains(othertag))
        {
            collidingtags.Add(othertag);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        string othertag = other.gameObject.tag;
        if (collidingtags.Contains(othertag))
        {
            collidingtags.Remove(othertag);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playermodel.GetComponent<Animator>() && !playermodel.GetComponent<Animator>().GetBool("WorldMap"))
        {
            playermodel.GetComponent<Animator>().SetBool("WorldMap", true);
        }
        Vector3 finalmovement = Vector3.zero;


        if (WorldMapManager.Instance.FastTravelMenu.activeSelf)
        {


            CC.Move(new Vector3(0f, -gravValue * Time.deltaTime, 0f));
            return;
        }
        Vector2 moveValue = _MoveAction.ReadValue<Vector2>();
        if (moveValue.magnitude != 0)
        {
            Vector3 movement = new Vector3(moveValue.x * speed * Time.deltaTime, 0.0f, moveValue.y * speed * Time.deltaTime);

            movement = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0) * movement;

            Vector3 newforward = movement.normalized;

            newforward.x = 0f;
            newforward.z = 0f;
            if (movement.normalized.magnitude != 0)
            {
                forwardtarget = movement.normalized;
            }
            finalmovement += movement;
        }
        else
        {
            //finalmovement += Vector3.Lerp(CC.velocity, Vector3.zero, 0.5f);
        }

        if (Mathf.Abs(playermodel.forward.x - forwardtarget.x) > 1.5f)
        {
            playermodel.forward = new Vector3(-playermodel.forward.x, playermodel.forward.y, playermodel.forward.z);
        }
        if (Mathf.Abs(playermodel.forward.z - forwardtarget.z) > 1.5f)
        {
            playermodel.forward = new Vector3(playermodel.forward.x, playermodel.forward.y, -playermodel.forward.z);
        }

        playermodel.forward = Vector3.Lerp(playermodel.forward, forwardtarget, 0.1f);

        Vector2 CamMoveValue = _MoveCamAction.ReadValue<Vector2>();

        if (CamMoveValue.x != 0)
        {
            CamHolder.localRotation = Quaternion.Euler(Vector3.Lerp(CamHolder.localRotation.eulerAngles, CamHolder.localRotation.eulerAngles + new Vector3(0f, CamMoveValue.x * cammovepersec * Time.deltaTime, 0f), 0.3f));
        }

        if (playermodel.GetComponent<Animator>())
        {
            if (Mathf.Abs(CC.velocity.x) > 0.1f || Mathf.Abs(CC.velocity.z) > 0.1f)
            {
                playermodel.GetComponent<Animator>().SetBool("Walk", true);
            }
            else
            {
                playermodel.GetComponent<Animator>().SetBool("Walk", false);
            }
        }

        // gravity

        finalmovement += new Vector3(0f, -gravValue * Time.deltaTime, 0f);

        CC.Move(finalmovement);

    }

    private void LateUpdate()
    {

        if (!collidingtags.Contains("Ground"))
        {
            if (DataScript.instance != null && DataScript.instance.GetComponent<SaveManager>().maxchapterreached >= minchapterforship)
            {
                isshippingCounter++;
            }
        }
        else
        {
            isshippingCounter = -(int)(0.5f / Time.deltaTime);
        }

        ManageMusic();


        if (isshippingCounter > 0)
        {
            if (!ShipModel.activeSelf)
            {
                HumanModel.SetActive(false);
                ShipModel.SetActive(true);
                playermodel = ShipModel.transform;
            }

            Waterwheel.Rotate(waterwheelrotationpersecond * Time.deltaTime * CC.velocity.magnitude / speed, 0f, 0f);

        }
        else
        {
            if (ShipModel.activeSelf)
            {
                HumanModel.SetActive(true);
                ShipModel.SetActive(false);
                playermodel = HumanModel.transform;
            }
        }
    }

    private void ManageMusic()
    {
        if (isshippingCounter <= 0)
        {

            if (fonduvalue < 1f)
            {
                fonduvalue += Time.deltaTime;
                _MusicEventEmiter.SetParameter("MusicBlend", fonduvalue);
            }
        }
        else
        {
            if (fonduvalue > 0f)
            {
                fonduvalue -= Time.deltaTime;
                _MusicEventEmiter.SetParameter("MusicBlend", fonduvalue);
            }

        }
    }



    public void MoveTo(Vector3 destination)
    {
        if (CC == null)
        {
            CC = GetComponent<CharacterController>();

        }
        CC.enabled = false;
        transform.position = destination;
        CC.enabled = true;
    }

}
