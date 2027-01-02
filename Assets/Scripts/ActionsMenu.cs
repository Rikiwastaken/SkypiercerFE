using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static CalculationToolsScript;
using static DataScript;
using static UnitScript;
public class ActionsMenu : MonoBehaviour
{

    public static ActionsMenu instance;

    public GameObject target;

    [SerializeField] private Button ActionsCancelButton;
    [SerializeField] private Button AttackButton;
    [SerializeField] private Button AttackCancelButton;
    [SerializeField] private GameObject AttackWindowGO;

    [SerializeField] private GameObject ItemsScript;
    [SerializeField] private GameObject CommandGO;
    [SerializeField] private GameObject SpecialCommandGO;

    [SerializeField] private TextMeshProUGUI unitAttackText;
    [SerializeField] private TextMeshProUGUI targetAttackText;
    [SerializeField] private Image unitSprite;
    [SerializeField] private Image targetSprite;
    [SerializeField] private TextMeshProUGUI UnitWeapon;
    [SerializeField] private TextMeshProUGUI TargetWeapon;
    [SerializeField] private TextMeshProUGUI UnitNameTMP;
    [SerializeField] private TextMeshProUGUI UnitHPTMP;
    [SerializeField] private TextMeshProUGUI TargetHPTMP;
    [SerializeField] private TextMeshProUGUI TargetNameTMP;
    [SerializeField] private GameObject UnitTelekinesis;
    [SerializeField] private GameObject TargetTelekinesis;
    [SerializeField] private TextMeshProUGUI UnitTileTMP;
    [SerializeField] private TextMeshProUGUI TargetTileTMP;

    [SerializeField] private Image UnitOrangeLifeBar;
    [SerializeField] private Image UnitGreenLifebar;
    [SerializeField] private Image TargetOrangeLifeBar;
    [SerializeField] private Image TargetGreenLifebar;

    [SerializeField] private Sprite EmptySprite;

    private GridScript GridScript;
    private WeatherManager _WeatherManager;

    public List<GameObject> targetlist;

    public bool incombat;

    private cameraScriptV2 cameraScriptV2;

    public int activetargetid;

    public bool confirmattack;
    public int CommandUsedID;

    private Color BaseButtonColor;
    private Color BaseButtonPressedColor;
    private Color BaseTextColor;
    private Color BaseImageColor;

    [SerializeField] private GameObject commandmenu;

    private AttackTurnScript attackTurnScript;

    public float DamageReductionWhenIntercepted;
    public float DamageReductionForIntercepter;
    private bool PreviousActivatedState = false;

    private bool isUnithealing;

    private InputAction _telekinesisaction;
    private InputAction _NextWeaponAction;
    private InputAction _PrevWeaponAction;
    private InputAction _CancelAction;
    private InputAction _NextTargetAction;
    private InputAction _PrevTargetAction;
    private InputAction _MovementAction;

    [SerializeField] private float expLevelAjustmentFactor = 4f; // The divisor for the level difference adjustment, can be tweaked for balance

    [SerializeField] private GameObject TextNumberPopup;

    private void OnDisable()
    {
        PreviousActivatedState = false;
    }

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _telekinesisaction = InputSystem.actions.FindAction("TelekinesisToggle");
        _NextWeaponAction = InputSystem.actions.FindAction("NextWeapon");
        _PrevWeaponAction = InputSystem.actions.FindAction("PreviousWeapon");
        _CancelAction = InputSystem.actions.FindAction("Cancel");
        _NextTargetAction = InputSystem.actions.FindAction("NextTarget");
        _PrevTargetAction = InputSystem.actions.FindAction("PreviousTarget");
        _MovementAction = InputSystem.actions.FindAction("Movement");
        GridScript = GridScript.instance;
        _WeatherManager = GridScript.GetComponent<WeatherManager>();
        cameraScriptV2 = cameraScriptV2.instance;
        attackTurnScript = FindAnyObjectByType<AttackTurnScript>();
        BaseButtonColor = transform.GetChild(0).GetComponent<Button>().colors.normalColor;
        BaseButtonPressedColor = transform.GetChild(0).GetComponent<Button>().colors.pressedColor;
        BaseTextColor = transform.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().color;
        BaseImageColor = transform.GetChild(0).GetComponent<Image>().color;
    }



    // Update is called once per frame
    void Update()
    {

        if (attackTurnScript != null && attackTurnScript.mapwascompleted)
        {
            incombat = false;
            return;
        }

        if (GridScript == null)
        {
            GridScript = GridScript.instance;
        }
        SelectionSafeGuard();
        ActionManager.instance.preventfromlockingafteraction = true;



        // guarantees attack button is selected when it hsould
        if (AttackButton.gameObject.activeSelf && AttackWindowGO.activeSelf)
        {
            GameObject selectedGO = EventSystem.current.currentSelectedGameObject;
            if (selectedGO == null || (selectedGO != AttackButton.gameObject && selectedGO != AttackCancelButton.gameObject))
            {
                EventSystem.current.SetSelectedGameObject(AttackButton.gameObject);
            }

        }


        if (_CancelAction.WasPressedThisFrame() && !ItemsScript.activeSelf && !CommandGO.activeSelf && !AttackWindowGO.activeSelf)
        {
            ActionsCancelButton.onClick.Invoke();
        }
        else if (_CancelAction.WasPressedThisFrame() && AttackWindowGO.activeSelf)
        {
            AttackCancelButton.onClick.Invoke();
        }

        if (targetlist != null && targetlist.Count > 0)
        {

            cameraScriptV2.Destination = targetlist[activetargetid].GetComponent<UnitScript>().UnitCharacteristics.currentTile.GridCoordinates;

            if (_telekinesisaction.WasPressedThisFrame())
            {
                ToggleTelekinesis(targetlist[activetargetid], isUnithealing);
            }
            if (!isUnithealing)
            {
                if (_NextWeaponAction.WasPressedThisFrame())
                {

                    NextWeapon(targetlist[activetargetid], target.GetComponent<UnitScript>().GetFirstWeapon(), isUnithealing);

                }
                if (_PrevWeaponAction.WasPressedThisFrame())
                {

                    PreviousWeapon(targetlist[activetargetid], target.GetComponent<UnitScript>().GetFirstWeapon(), isUnithealing);
                }
            }



            if (_NextTargetAction.WasPressedThisFrame() || (_MovementAction.WasPerformedThisFrame() && _MovementAction.ReadValue<Vector2>().x > 0))
            {
                if (activetargetid < targetlist.Count - 1)
                {
                    activetargetid++;
                }
                else
                {
                    activetargetid = 0;
                }
                if (isUnithealing)
                {
                    if (target != null && targetlist[activetargetid] != null)
                    {
                        initializeHealingWindows(target.GetComponent<UnitScript>(), targetlist[activetargetid].GetComponent<UnitScript>());
                    }

                }
                else
                {
                    if (target != null && targetlist[activetargetid] != null)
                    {
                        initializeAttackWindows(target.GetComponent<UnitScript>(), targetlist[activetargetid].GetComponent<UnitScript>());
                    }
                }

            }
            if (_PrevTargetAction.WasPressedThisFrame() || (_MovementAction.WasPerformedThisFrame() && _MovementAction.ReadValue<Vector2>().x < 0))
            {
                if (activetargetid > 0)
                {
                    activetargetid--;
                }
                else
                {
                    activetargetid = targetlist.Count - 1;
                }
                if (isUnithealing)
                {
                    if (target != null && targetlist[activetargetid] != null)
                    {
                        initializeHealingWindows(target.GetComponent<UnitScript>(), targetlist[activetargetid].GetComponent<UnitScript>());
                    }

                }
                else
                {
                    if (target != null && targetlist[activetargetid] != null)
                    {
                        initializeAttackWindows(target.GetComponent<UnitScript>(), targetlist[activetargetid].GetComponent<UnitScript>());
                    }
                }
            }
            if (CommandUsedID == 0)
            {
                if (activetargetid < targetlist.Count)
                {
                    cameraScriptV2.Destination = targetlist[activetargetid].GetComponent<UnitScript>().UnitCharacteristics.currentTile.GridCoordinates;
                    CheckCorrectInfo(target, targetlist[activetargetid], isUnithealing);
                }
                else
                {
                    cameraScriptV2.Destination = target.GetComponent<UnitScript>().UnitCharacteristics.currentTile.GridCoordinates;
                }

            }
        }
        else if (target != null && target.GetComponent<UnitScript>().UnitCharacteristics.affiliation.ToLower() == "playable")
        {
            if (_NextWeaponAction.WasPressedThisFrame())
            {
                target.GetComponent<UnitScript>().GetNextWeapon();

            }
            if (_PrevWeaponAction.WasPressedThisFrame())
            {
                target.GetComponent<UnitScript>().GetPreviousWeapon();
            }
        }
    }

    private void LateUpdate()
    {
        if (PreviousActivatedState != gameObject.activeSelf)
        {
            ActivationAchanged();
            PreviousActivatedState = gameObject.activeSelf;
        }
    }

    /// <summary>
    /// Method that is called when the action menu is activated or deactivated, it updates the colors of the buttons and text to show which actions are available based on the selected unit and its target, it also checks if the tutorial is active and updates the buttons accordingly, it also updates the camera destination to the target if there are targets available
    /// </summary>
    private void ActivationAchanged()
    {
        if (GridScript == null)
        {
            GridScript = GridScript.instance;
        }



        for (int i = 0; i < transform.childCount; i++)
        {
            var colors = transform.GetChild(i).GetComponent<Button>().colors;
            colors.normalColor = BaseButtonColor;
            colors.pressedColor = BaseButtonPressedColor;
            transform.GetChild(i).GetComponent<Image>().color = BaseImageColor;
            transform.GetChild(i).GetComponent<Button>().colors = colors;
            transform.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().color = BaseTextColor;
        }

        target = GridScript.GetSelectedUnitGameObject();

        if (target.GetComponent<UnitScript>().GetCommands().Count > 0)
        {
            var colors = transform.GetChild(3).GetComponent<Button>().colors;
            colors.normalColor = BaseButtonColor;
            colors.pressedColor = BaseButtonPressedColor;
            transform.GetChild(3).GetComponent<Image>().color = BaseImageColor;
            transform.GetChild(3).GetComponent<Button>().colors = colors;

        }
        else
        {

            var colors = transform.GetChild(3).GetComponent<Button>().colors;
            colors.normalColor = Color.gray;
            colors.pressedColor = Color.gray;
            transform.GetChild(3).GetComponent<Image>().color = new Color(1f, 1f, 1f);
            transform.GetChild(3).GetComponent<Button>().colors = colors;

        }

        if (target.GetComponent<UnitScript>().GetSpectialInteraction().Count > 0)
        {
            var colors = transform.GetChild(4).GetComponent<Button>().colors;
            colors.normalColor = BaseButtonColor;
            colors.pressedColor = BaseButtonPressedColor;
            transform.GetChild(4).GetComponent<Image>().color = new Color(1f, 1f, 0f);
            transform.GetChild(4).GetComponent<Button>().colors = colors;

            transform.GetChild(4).GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
        }
        else
        {

            var colors = transform.GetChild(4).GetComponent<Button>().colors;
            colors.normalColor = Color.gray;
            colors.pressedColor = Color.gray;
            transform.GetChild(4).GetComponent<Image>().color = new Color(1f, 1f, 1f);
            transform.GetChild(4).GetComponent<Button>().colors = colors;

            transform.GetChild(4).GetComponentInChildren<TextMeshProUGUI>().color = BaseTextColor;
        }

        if (!CanHeal(target.GetComponent<UnitScript>().UnitCharacteristics))
        {
            var colors = transform.GetChild(1).GetComponent<Button>().colors;
            colors.normalColor = Color.gray;
            colors.pressedColor = Color.gray;
            transform.GetChild(1).GetComponent<Image>().color = new Color(1f, 1f, 1f);
            transform.GetChild(1).GetComponent<Button>().colors = colors;

            transform.GetChild(1).GetComponentInChildren<TextMeshProUGUI>().color = BaseTextColor;
            //if (!transform.GetChild(1).gameObject.activeSelf)
            //{
            //    transform.GetChild(1).gameObject.SetActive(true);
            //}
        }


        if (TutorialScript.instance != null && TutorialScript.instance.enabled && !TutorialScript.instance.tutorialisover)
        {
            var colors = transform.GetChild(0).GetComponent<Button>().colors;
            colors.normalColor = Color.gray;
            colors.pressedColor = Color.gray;

            if (TutorialScript.instance.secondenemyattacked)
            {
                transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 1f, 1f);
                transform.GetChild(0).GetComponent<Button>().colors = colors;
                transform.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
            }
            else
            {
                transform.GetChild(5).GetComponent<Image>().color = new Color(1f, 1f, 1f);
                transform.GetChild(5).GetComponent<Button>().colors = colors;
                transform.GetChild(5).GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
            }

            transform.GetChild(1).GetComponent<Image>().color = new Color(1f, 1f, 1f);
            transform.GetChild(1).GetComponent<Button>().colors = colors;
            transform.GetChild(1).GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
            transform.GetChild(2).GetComponent<Image>().color = new Color(1f, 1f, 1f);
            transform.GetChild(2).GetComponent<Button>().colors = colors;
            transform.GetChild(2).GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
            transform.GetChild(3).GetComponent<Image>().color = new Color(1f, 1f, 1f);
            transform.GetChild(3).GetComponent<Button>().colors = colors;
            transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
            transform.GetChild(4).GetComponent<Image>().color = new Color(1f, 1f, 1f);
            transform.GetChild(4).GetComponent<Button>().colors = colors;
            transform.GetChild(4).GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
            transform.GetChild(6).GetComponent<Image>().color = new Color(1f, 1f, 1f);
            transform.GetChild(6).GetComponent<Button>().colors = colors;
            transform.GetChild(6).GetComponentInChildren<TextMeshProUGUI>().color = Color.black;

        }
    }

    private void CheckCorrectInfo(GameObject unit, GameObject enemy, bool ishealing)
    {
        string unitweaponname = unit.GetComponent<UnitScript>().GetFirstWeapon().Name;
        string enemyweaponname = enemy.GetComponent<UnitScript>().GetFirstWeapon().Name;

        if (!unitAttackText.text.Contains(unitweaponname) || !targetAttackText.text.Contains(enemyweaponname))
        {
            if (ishealing)
            {
                if (target != null && targetlist[activetargetid] != null)
                {
                    initializeHealingWindows(target.GetComponent<UnitScript>(), targetlist[activetargetid].GetComponent<UnitScript>());
                }
            }
            else
            {
                if (target != null && targetlist[activetargetid] != null)
                {
                    initializeAttackWindows(target.GetComponent<UnitScript>(), targetlist[activetargetid].GetComponent<UnitScript>());
                }

            }
        }
    }

    private void WeaponChange(bool ishealing)
    {


        (int range, bool frapperenmelee, string type) = target.GetComponent<UnitScript>().GetRangeMeleeAndType();
        GridScript.ShowAttackAfterMovement(range, frapperenmelee, new List<GridSquareScript>() { target.GetComponent<UnitScript>().UnitCharacteristics.currentTile }, ishealing, target.GetComponent<UnitScript>().UnitCharacteristics);
        GridScript.lockedattacktiles = GridScript.attacktiles;
        GridScript.lockedhealingtiles = GridScript.healingtiles;
        GridScript.Recolor();

    }

    private void NextWeapon(GameObject PreviousFoe, equipment initialweapon, bool ishealing)
    {

        target.GetComponent<UnitScript>().GetNextWeapon();
        WeaponChange(ishealing);
        bool enemytargettable = false;
        foreach (GridSquareScript tile in GridScript.lockedattacktiles)
        {
            if (tile == PreviousFoe.GetComponent<UnitScript>().UnitCharacteristics.currentTile)
            {
                enemytargettable = true;
                break;
            }
        }
        if (enemytargettable || target.GetComponent<UnitScript>().UnitCharacteristics.equipments[0] == initialweapon)
        {
            FindAttackers();
        }
        else
        {
            NextWeapon(PreviousFoe, initialweapon, ishealing);
        }

    }

    private bool CanHeal(Character currentchar)
    {
        foreach (equipment weapon in currentchar.equipments)
        {
            if (weapon != null && weapon.type != null && weapon.type != "" && weapon.type.ToLower() == "staff")
            {
                return true;
            }
        }
        return false;
    }

    private void PreviousWeapon(GameObject PreviousFoe, equipment initialweapon, bool ishealing)
    {
        target.GetComponent<UnitScript>().GetPreviousWeapon();
        WeaponChange(ishealing);
        bool enemytargettable = false;
        foreach (GridSquareScript tile in GridScript.lockedattacktiles)
        {
            if (tile == PreviousFoe.GetComponent<UnitScript>().UnitCharacteristics.currentTile)
            {
                enemytargettable = true;
                break;
            }
        }
        if (enemytargettable || target.GetComponent<UnitScript>().UnitCharacteristics.equipments[0] == initialweapon)
        {
            FindAttackers();
        }
        else
        {
            PreviousWeapon(PreviousFoe, initialweapon, ishealing);
        }

    }

    private void ToggleTelekinesis(GameObject PreviousFoe, bool ishealing)
    {
        if (!allowtelekinesisChangeFromTutorial())
        {
            return;
        }

        UnitScript targetUnitScript = target.GetComponent<UnitScript>();

        targetUnitScript.ToggleTelekinesis();
        if (targetUnitScript.UnitCharacteristics.statusEffects.ConcussionTunrs > 0)
        {
            targetUnitScript.ToggleTelekinesis(false);
        }
        WeaponChange(ishealing);
        targetUnitScript.UpdateWeaponModel();
        bool enemytargettable = false;
        GridSquareScript PreviousFoeTile = PreviousFoe.GetComponent<UnitScript>().UnitCharacteristics.currentTile;
        foreach (GridSquareScript tile in GridScript.lockedattacktiles)
        {
            if (PreviousFoeTile == tile)
            {
                enemytargettable = true;
                break;
            }
        }
        if (enemytargettable)
        {

            FindAttackers();
            return;
        }
        else
        {
            NextWeapon(PreviousFoe, targetUnitScript.UnitCharacteristics.equipments[0], ishealing);
        }
        enemytargettable = false;

        Debug.Log(GridScript.lockedattacktiles);
        foreach (GridSquareScript tile in GridScript.lockedattacktiles)
        {

            if (PreviousFoeTile == tile)
            {
                enemytargettable = true;
                break;
            }
        }
        if (enemytargettable)
        {

            FindAttackers();
        }
        else
        {

            targetUnitScript.ToggleTelekinesis();
            if (targetUnitScript.UnitCharacteristics.statusEffects.ConcussionTunrs > 0)
            {
                targetUnitScript.ToggleTelekinesis(false);
            }
            WeaponChange(ishealing);
            FindAttackers();
        }
    }

    public void ResetTargets()
    {
        targetlist = null;
    }

    private (List<equipment>, List<int>) previouscharacterstate(Character character)
    {
        List<equipment> previousequipmentstate = new List<equipment>();
        List<int> previousequipmentIDstate = new List<int>();
        for (int i = 0; i < Mathf.Max(character.equipments.Count, character.equipmentsIDs.Count); i++)
        {
            if (i < character.equipments.Count)
            {
                previousequipmentstate.Add(character.equipments[i]);
            }
            if (i < character.equipmentsIDs.Count)
            {
                previousequipmentIDstate.Add(character.equipmentsIDs[i]);
            }
        }
        return (previousequipmentstate, previousequipmentIDstate);
    }

    private void ResetCharacterEquipment(Character character, List<equipment> previousequipmentstate, List<int> previousequipmentIDstate)
    {
        character.equipments = previousequipmentstate;
        character.equipmentsIDs = previousequipmentIDstate;
    }

    /// <summary>
    /// Method that is called when the attack command is selected, it tries to find a weapon to be able to attack an enemy, if no enemy is found it tries other weapons , if still no enemy is found it resets the character equipment to the previous state, it also updates the attack range and targetable enemies based on the current weapon and telekinesis settings
    /// </summary>
    public void AttackCommand(bool ishealing)
    {
        if (target == null)
        {
            return;
        }
        UnitScript targetUnitScript = target.GetComponent<UnitScript>();
        if (ishealing)
        {
            int safeguard = 0;
            while (targetUnitScript.GetFirstWeapon().type.ToLower() != "staff" && safeguard < 10)
            {
                targetUnitScript.GetNextWeapon();
                safeguard++;
            }
            if (safeguard >= 10)
            {
                return;
            }
        }
        isUnithealing = ishealing;
        CommandUsedID = 0;
        // on essaie de trouver une arme pour pouvoir attaquer un ennemi


        Character targetcharacter = targetUnitScript.UnitCharacteristics;
        FindAttackers(false, 0, ishealing);
        List<equipment> previousequipmentstate = new List<equipment>();
        List<int> previousequipmentIDstate = new List<int>();
        (previousequipmentstate, previousequipmentIDstate) = previouscharacterstate(targetcharacter);
        if (targetlist.Count == 0) //ici pas d'ennemi trouve donc on essaie d'autres armes
        {
            if (!ishealing)
            {
                List<equipment> weapons = targetUnitScript.GetAllWeapons();
                foreach (equipment weapon in weapons)
                {
                    int rangebonus = 0;
                    bool frapperenmelee = true;
                    if (targetcharacter.telekinesisactivated)
                    {
                        rangebonus = 1;
                        if (targetUnitScript.GetSkill(33))
                        {
                            List<int> Skillvalues = DataScript.instance.SkillList[33].SkillValues;
                            float multiplier = targetUnitScript.GetSkillLevelMultiplier(33);
                            int RangeBonus = (int)(Skillvalues[0] * multiplier);
                            rangebonus += RangeBonus;
                        }
                    }
                    if (weapon.type.ToLower() == "bow")
                    {
                        frapperenmelee = false;
                    }

                    GridScript.ShowAttackAfterMovement(weapon.Range + rangebonus, frapperenmelee, new List<GridSquareScript>() { targetUnitScript.UnitCharacteristics.currentTile }, false, targetUnitScript.UnitCharacteristics);
                    GridScript.lockedattacktiles = GridScript.attacktiles;
                    GridScript.lockedhealingtiles = GridScript.healingtiles;
                    GridScript.Recolor();
                    FindAttackers();
                    if (targetlist.Count > 0 && weapon != targetUnitScript.Fists)
                    {
                        targetUnitScript.EquipWeapon(weapon);
                        return;
                    }
                }
            }


        }
        if (targetlist.Count == 0)  //Finalement pas d'ennemi donc on remet le reglage original de telekinesie
        {
            ResetCharacterEquipment(targetcharacter, previousequipmentstate, previousequipmentIDstate);

        }
        equipment newweapon = targetUnitScript.GetFirstWeapon();

        int newrangebonus = 0;
        bool newfrapperenmelee = true;
        if (targetcharacter.telekinesisactivated)
        {
            // if (newweapon.type.ToLower() == "bow")
            // {
            //     newrangebonus = 2;
            // }
            // else
            // {
            //     newrangebonus = 1;
            // }
            newrangebonus = 1;
            if (targetUnitScript.GetSkill(33))
            {
                List<int> Skillvalues = DataScript.instance.SkillList[33].SkillValues;
                float multiplier = targetUnitScript.GetSkillLevelMultiplier(33);
                int RangeBonus = (int)(Skillvalues[0] * multiplier);
                newrangebonus += RangeBonus;
            }
        }
        if (newweapon.type.ToLower() == "bow")
        {
            newfrapperenmelee = false;
        }
        Character newchartarget = targetUnitScript.UnitCharacteristics;
        GridScript.ShowAttackAfterMovement(newweapon.Range + newrangebonus, newfrapperenmelee, new List<GridSquareScript>() { newchartarget.currentTile }, false, newchartarget);
    }


    public void ActivateCommand(int CommandID)
    {
        FindAttackers(true, CommandID);
    }

    /// <summary>
    /// Method that is called when the attack is confirmed, it sets the target as already played, it resets the target list and command used, it recolors the grid, it sets the current character in the action manager to null, it sets the camera in combat to false, it prevents from locking after action to true, it also triggers the retreat of the target if they have the skill to be able to move again after attacking (canto/retreat)
    /// </summary>
    public void FinalizeAttack()
    {
        target.GetComponent<UnitScript>().UnitCharacteristics.alreadyplayed = true;
        targetlist = new List<GameObject>();
        GameObject oldtarget = target;
        target = null;
        CommandUsedID = 0;
        GridScript.Recolor();
        confirmattack = false;
        ActionManager.instance.currentcharacter = null;
        incombat = false;
        ActionManager.instance.preventfromlockingafteraction = true;
        oldtarget.GetComponent<UnitScript>().RetreatTrigger(); // Canto/Retreat (move again after action)
    }
    public void ConfirmAttack()
    {
        if (targetlist.Count > 0)
        {
            confirmattack = true;
            AttackWindowGO.SetActive(false);
            gameObject.SetActive(false);
            GridScript.ResetAllSelections();
        }
    }


    /// <summary>
    /// Method that is called to find the possible targets for an attack or a command*
    /// </summary>
    /// <param name="usecommand"></param>
    /// <param name="commandID"></param>
    private void FindAttackers(bool usecommand = false, int commandID = 0, bool ishealing = false)
    {

        targetlist = new List<GameObject>();

        if (GridScript == null)
        {
            GridScript = GridScript.instance;
        }
        UnitScript targetUnitScript = target.GetComponent<UnitScript>();

        if (usecommand)
        {

            Skill command = DataScript.instance.SkillList[commandID]; // targetting : 0 enemies, 1 allies, 2 walls, 3 self, 4 allunits
            CommandUsedID = command.ID;
            if (command.targettype == 0)
            {
                Character chartarget = targetUnitScript.UnitCharacteristics;
                GridScript.ShowAttackAfterMovement(command.range, true, new List<GridSquareScript>() { chartarget.currentTile }, false, chartarget);
                GridScript.lockedattacktiles = GridScript.attacktiles;

                foreach (GridSquareScript tile in GridScript.lockedattacktiles)
                {
                    GameObject potentialtarget = GridScript.GetUnit(tile);
                    if (potentialtarget != null)
                    {
                        UnitScript potentialtargetUnitScript = potentialtarget.GetComponent<UnitScript>();
                        if (potentialtargetUnitScript != null && potentialtargetUnitScript.UnitCharacteristics.affiliation != "playable")
                        {
                            if ((commandID != 56 && commandID != 79) || (commandID == 56 && potentialtargetUnitScript.UnitCharacteristics.UnitSkill != 0 && !potentialtargetUnitScript.copied) || (commandID == 79 && potentialtargetUnitScript.GetFirstWeapon().Currentuses > 0)) //copy ad break
                            {
                                targetlist.Add(potentialtarget);
                            }
                        }
                    }

                }
                if (targetlist.Count > 0)
                {
                    activetargetid = 0;
                    initializeSkillWindow(target.GetComponent<UnitScript>(), targetlist[activetargetid], command);
                    for (int i = 0; i < transform.childCount; i++)
                    {
                        transform.GetChild(i).gameObject.SetActive(false);
                    }
                    AttackButton.GetComponentInChildren<TextMeshProUGUI>().text = "Use";
                    AttackButton.Select();
                }

            }
            else if (command.targettype == 1)
            {
                Character chartarget = targetUnitScript.UnitCharacteristics;
                GridScript.ShowAttackAfterMovement(command.range, true, new List<GridSquareScript>() { chartarget.currentTile }, true, chartarget);
                GridScript.lockedhealingtiles = GridScript.healingtiles;
                foreach (GridSquareScript tile in GridScript.lockedhealingtiles)
                {
                    GameObject potentialtarget = GridScript.GetUnit(tile);
                    if (potentialtarget != null && potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.affiliation == "playable" && potentialtarget != target)
                    {
                        if (commandID == 48 && potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.motivateusedthisturn) //Motivate was already used on the character
                        {
                            continue;
                        }
                        targetlist.Add(potentialtarget);
                    }
                }
                if (targetlist.Count > 0)
                {
                    activetargetid = 0;
                    initializeSkillWindow(target.GetComponent<UnitScript>(), targetlist[activetargetid], command);
                    for (int i = 0; i < transform.childCount; i++)
                    {
                        transform.GetChild(i).gameObject.SetActive(false);
                    }
                    AttackButton.GetComponentInChildren<TextMeshProUGUI>().text = "Use";
                    AttackButton.Select();
                }
            }
            else if (command.targettype == 2)
            {
                GridSquareScript positiontile = targetUnitScript.UnitCharacteristics.currentTile;
                for (int i = -command.range; i <= command.range; i++)
                {
                    for (int j = -command.range; j <= command.range; j++)
                    {
                        if (Mathf.Abs(i) + Mathf.Abs(j) <= command.range)
                        {
                            Vector2 posoffset = new Vector2(i, j);
                            GridSquareScript newpositiontile = GridScript.GetTile(positiontile.GridCoordinates + posoffset);
                            if (newpositiontile != null)
                            {
                                if (newpositiontile.isobstacle && checkIfSmallWall(positiontile, newpositiontile))
                                {
                                    targetlist.Add(newpositiontile.gameObject);
                                }
                            }
                        }
                    }
                }
                if (targetlist.Count > 0)
                {
                    activetargetid = 0;
                    initializeSkillWindow(target.GetComponent<UnitScript>(), targetlist[activetargetid], command);
                    for (int i = 0; i < transform.childCount; i++)
                    {
                        transform.GetChild(i).gameObject.SetActive(false);
                    }
                    AttackButton.GetComponentInChildren<TextMeshProUGUI>().text = "Use";
                    AttackButton.Select();
                }
            }
            else if (command.targettype == 3)
            {
                targetlist.Add(target.gameObject);
                if (commandID == 96) //Power Transfer
                {
                    targetlist = new List<GameObject>() { targetUnitScript.GetBattallionLeader() };
                }
                activetargetid = 0;
                initializeSkillWindow(target.GetComponent<UnitScript>(), targetlist[activetargetid], command);
                for (int i = 0; i < transform.childCount; i++)
                {
                    transform.GetChild(i).gameObject.SetActive(false);
                }
                AttackButton.GetComponentInChildren<TextMeshProUGUI>().text = "Use";
                AttackButton.Select();
            }
            else if (command.targettype == 4)
            {
                Character chartarget = targetUnitScript.UnitCharacteristics;
                GridScript.ShowAttackAfterMovement(command.range, true, new List<GridSquareScript>() { chartarget.currentTile }, false, chartarget);
                if (commandID == 81 || commandID == 82) // Hook and Throw
                {
                    Vector2 chartargetposition = chartarget.currentTile.GridCoordinates;
                    List<GridSquareScript> newtileslist = new List<GridSquareScript>();
                    foreach (GridSquareScript tile in GridScript.attacktiles)
                    {
                        if (Mathf.Abs(tile.GridCoordinates.x) - Mathf.Abs(chartargetposition.x) == 0 || Mathf.Abs(tile.GridCoordinates.y) - Mathf.Abs(chartargetposition.y) == 0) // check if characters are aligned
                        {
                            newtileslist.Add(tile);
                        }
                    }
                    GridScript.attacktiles = newtileslist;
                }
                GridScript.lockedattacktiles = GridScript.attacktiles;

                foreach (GridSquareScript tile in GridScript.lockedattacktiles)
                {
                    GameObject potentialtarget = GridScript.GetUnit(tile);
                    if (potentialtarget != null)
                    {
                        if (commandID == 81) // Hook
                        {
                            if (ManhattanDistance(chartarget, potentialtarget.GetComponent<UnitScript>().UnitCharacteristics) > 1)
                            {

                                Vector2 chartargetposition = chartarget.currentTile.GridCoordinates;
                                Vector2 potentialtargetposition = potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.currentTile.GridCoordinates;

                                Vector2 direction = (potentialtargetposition - chartargetposition).normalized;
                                GridSquareScript potentialblockerTile = GridScript.GetTile(chartargetposition + direction);
                                GameObject potentialblocker = GridScript.GetUnit(potentialblockerTile);
                                if (potentialblocker == null && chartarget.AjustedStats.Psyche > potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.AjustedStats.Resistance)
                                {
                                    targetlist.Add(potentialtarget);
                                }
                            }
                        }
                        else if (commandID == 82) // Throw
                        {
                            if (ManhattanDistance(chartarget, potentialtarget.GetComponent<UnitScript>().UnitCharacteristics) == 1)
                            {

                                Vector2 chartargetposition = chartarget.currentTile.GridCoordinates;
                                Vector2 potentialtargetposition = potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.currentTile.GridCoordinates;

                                Vector2 direction = (potentialtargetposition - chartargetposition).normalized;
                                GridSquareScript potentialblockerTile = GridScript.GetTile(chartargetposition + direction * 3);
                                GameObject potentialblocker = GridScript.GetUnit(potentialblockerTile);
                                if (potentialblocker == null && chartarget.AjustedStats.Strength > potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.AjustedStats.Defense)
                                {

                                    targetlist.Add(potentialtarget);
                                }
                                else
                                {
                                    potentialblockerTile = GridScript.GetTile(chartargetposition + direction * 2);
                                    potentialblocker = GridScript.GetUnit(potentialblockerTile);
                                    if (potentialblocker == null && chartarget.AjustedStats.Strength > potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.AjustedStats.Defense)
                                    {
                                        targetlist.Add(potentialtarget);
                                    }
                                }
                            }
                        }
                        else if (commandID == 114) // Study
                        {
                            Character charpotentialTarget = potentialtarget.GetComponent<UnitScript>().UnitCharacteristics;
                            if (charpotentialTarget.UnitSkill > 0 || (charpotentialTarget.SecondUnitSkill > 0 && charpotentialTarget.SecondSkillUnlocked) || charpotentialTarget.EquipedSkills.Count > 0)
                            {
                                targetlist.Add(potentialtarget);
                            }
                        }
                        else
                        {
                            targetlist.Add(potentialtarget);
                        }
                    }
                }
                if (targetlist.Count > 0)
                {
                    activetargetid = 0;
                    initializeSkillWindow(target.GetComponent<UnitScript>(), targetlist[activetargetid], command);
                    for (int i = 0; i < transform.childCount; i++)
                    {
                        transform.GetChild(i).gameObject.SetActive(false);
                    }
                    AttackButton.GetComponentInChildren<TextMeshProUGUI>().text = "Use";
                    AttackButton.Select();
                }
            }

            if (targetlist.Count == 0)
            {
                commandmenu.SetActive(true);
            }
        }
        else
        {
            CommandUsedID = 0;

            if (ishealing)
            {
                (int range, bool melee) = targetUnitScript.GetRangeAndMele();
                Character chartarget = targetUnitScript.UnitCharacteristics;
                GridScript.ShowAttackAfterMovement(range, melee, new List<GridSquareScript>() { chartarget.currentTile }, true, chartarget);
                GridScript.lockedhealingtiles = GridScript.healingtiles;
                foreach (GridSquareScript tile in GridScript.lockedhealingtiles)
                {
                    GameObject potentialtarget = GridScript.GetUnit(tile);
                    if (potentialtarget != null && potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.currentHP < potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.AjustedStats.HP && (potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.affiliation == "playable" || (potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.affiliation == "other" && !potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.attacksfriends)) && potentialtarget != target)
                    {
                        targetlist.Add(potentialtarget);
                    }
                }
                if (targetlist.Count > 0)
                {
                    activetargetid = 0;
                    initializeHealingWindows(target.GetComponent<UnitScript>(), targetlist[activetargetid].GetComponent<UnitScript>());
                    for (int i = 0; i < transform.childCount; i++)
                    {
                        transform.GetChild(i).gameObject.SetActive(false);
                    }
                    AttackButton.GetComponentInChildren<TextMeshProUGUI>().text = "Heal";
                    AttackButton.Select();
                }
            }
            else
            {
                (int range, bool melee) = targetUnitScript.GetRangeAndMele();
                GridScript.ShowAttackAfterMovement(range, melee, new List<GridSquareScript>() { targetUnitScript.UnitCharacteristics.currentTile }, false, targetUnitScript.UnitCharacteristics);
                foreach (GridSquareScript tile in GridScript.attacktiles)
                {
                    GameObject potentialtarget = GridScript.GetUnit(tile);
                    if (potentialtarget != null && !potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.enemyStats.hidden && (potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.affiliation == "enemy" || (target.GetComponent<UnitScript>().UnitCharacteristics.affiliation == "playable" && potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.affiliation == "breakable") || (potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.affiliation == "other" && potentialtarget.GetComponent<UnitScript>().UnitCharacteristics.attacksfriends)))
                    {
                        targetlist.Add(potentialtarget);
                    }
                }
                if (targetlist.Count > 0)
                {
                    activetargetid = 0;
                    initializeAttackWindows(target.GetComponent<UnitScript>(), targetlist[activetargetid].GetComponent<UnitScript>());
                    for (int i = 0; i < transform.childCount; i++)
                    {
                        transform.GetChild(i).gameObject.SetActive(false);
                    }
                    AttackButton.GetComponentInChildren<TextMeshProUGUI>().text = "Attack";
                    AttackButton.Select();
                }
            }
        }

    }

    private bool checkIfSmallWall(GridSquareScript initialtile, GridSquareScript targettile)
    {

        Vector2 coorddiff = targettile.GridCoordinates - initialtile.GridCoordinates;


        int normalizedx = 0;
        int normalizedy = 0;

        if (coorddiff.x != 0)
        {
            normalizedx = (int)(coorddiff.x / Mathf.Abs(coorddiff.x));
        }
        if (coorddiff.y != 0)
        {
            normalizedy = (int)(coorddiff.y / Mathf.Abs(coorddiff.y));
        }
        Vector2 offset = new Vector2(normalizedx, normalizedy);

        if (GridScript.CheckIfPositionIsLegal(targettile.GridCoordinates + offset))
        {
            if (!GridScript.GetTile(targettile.GridCoordinates + offset).isobstacle && GridScript.GetUnit(GridScript.GetTile(targettile.GridCoordinates + offset)) == null)
            {
                return true;
            }
        }

        return false;
    }

    private void SelectionSafeGuard()
    {
        if (GameOverScript.instance != null && GameOverScript.instance.gameObject.activeSelf)
        {
            return;
        }
        GameObject currentSelected = EventSystem.current.currentSelectedGameObject;

        List<GameObject> listofChildren = new List<GameObject>();
        for (int i = 0; i < transform.childCount; i++)
        {
            listofChildren.Add(transform.GetChild(i).gameObject);
        }
        if (currentSelected != null)
        {
            if ((!currentSelected.activeSelf || !listofChildren.Contains(currentSelected)) && !ItemsScript.activeSelf && !CommandGO.activeSelf && !SpecialCommandGO.activeSelf && transform.GetChild(0).gameObject.activeSelf)
            {
                FindAnyObjectByType<EventSystem>().SetSelectedGameObject(transform.GetChild(0).gameObject);
            }
        }
        else if (!ItemsScript.activeSelf && !CommandGO.activeSelf && !SpecialCommandGO.activeSelf && transform.GetChild(0).gameObject.activeSelf)
        {
            FindAnyObjectByType<EventSystem>().SetSelectedGameObject(transform.GetChild(0).gameObject);
        }


    }

    public void initializeAttackWindows(UnitScript unit, UnitScript target)
    {


        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.UnitCharacteristics;
        AttackWindowGO.gameObject.SetActive(true);

        AllStatsSkillBonus Unitstatbonus = unit.GetStatSkillBonus(target, false);
        AllStatsSkillBonus Targetstatbonus = target.GetStatSkillBonus(unit, false);


        (UnitScript doubleattacker, bool tripleattack) = CalculatedoubleAttack(unit, target, Unitstatbonus, Targetstatbonus);



        string damageunittxt = "";
        int BaseUnitdmg = CalculateDamage(unit, Unitstatbonus, target, Targetstatbonus);
        int BaseTargetdmg = CalculateDamage(target, Targetstatbonus, unit, Unitstatbonus);
        int FinalUnitdmg = BaseUnitdmg;
        int FinalTargetdmg = BaseTargetdmg;





        if (CheckifInRange(unit, target) || target.GetSkill(38) || target.GetSkill(77) || target.GetSkill(122)) //Spite, Caelum General, Advanced Machinery
        {
            if (doubleattacker == target)
            {
                if (tripleattack)
                {
                    FinalTargetdmg *= 3;
                }
                else
                {
                    FinalTargetdmg *= 2;
                }

            }
        }
        else
        {
            FinalTargetdmg = 0;
        }

        if (doubleattacker == unit)
        {
            if (tripleattack)
            {
                FinalUnitdmg *= 3;
            }
            else
            {
                FinalUnitdmg *= 2;
            }

        }


        if (doubleattacker == unit)
        {
            if (tripleattack)
            {
                damageunittxt += BaseUnitdmg + " x 3";
            }
            else
            {
                damageunittxt += BaseUnitdmg + " x 2";
            }

        }
        else
        {
            damageunittxt += BaseUnitdmg;
        }

        string UnitText = "<align=left>" + (int)Mathf.Max(charunit.currentHP - FinalTargetdmg, 0f) + "<align=center>\n";

        UnitText += damageunittxt;

        int unithit = CalculateHit(unit, target, Unitstatbonus, Targetstatbonus);
        int unitcrit = CalculateCrit(unit, target, Unitstatbonus, Targetstatbonus);

        UnitText += "Hit : " + unithit + " %\n";
        UnitText += "Crit : " + unitcrit + " %\n";

        SetupCombatHUD(unit.gameObject, true, true, (int)Mathf.Max(charunit.currentHP - FinalTargetdmg, 0f), false, damageunittxt, unithit + "%", unitcrit + "%");

        if (CheckifInRange(unit, target) || target.GetSkill(38) || target.GetSkill(77) || target.GetSkill(122)) //Spite, Caelum General, Advanced Machinery
        {
            string TargetDmgText = "";
            if (doubleattacker == target)
            {
                if (tripleattack)
                {
                    TargetDmgText += BaseTargetdmg + " x 3";
                }
                else
                {
                    TargetDmgText += BaseTargetdmg + " x 2";
                }

            }
            else
            {
                TargetDmgText += BaseTargetdmg;
            }


            int targethit = CalculateHit(target, unit, Targetstatbonus, Unitstatbonus);
            int targetcrit = CalculateCrit(target, unit, Targetstatbonus, Unitstatbonus);

            SetupCombatHUD(target.gameObject, false, true, (int)Mathf.Max(chartarget.currentHP - FinalUnitdmg, 0f), false, TargetDmgText, targethit + "%", targetcrit + "%");
        }
        else
        {
            SetupCombatHUD(target.gameObject, false, true, (int)Mathf.Max(chartarget.currentHP - FinalUnitdmg, 0f));
        }


        if (doubleattacker == unit)
        {
            if (tripleattack)
            {
                TargetGreenLifebar.fillAmount = (float)(chartarget.currentHP - BaseUnitdmg * 3) / (float)chartarget.AjustedStats.HP;
                TargetOrangeLifeBar.fillAmount = (float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP;
            }
            else
            {
                TargetGreenLifebar.fillAmount = (float)(chartarget.currentHP - BaseUnitdmg * 2) / (float)chartarget.AjustedStats.HP;
                TargetOrangeLifeBar.fillAmount = (float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP;
            }

        }
        else
        {
            TargetGreenLifebar.fillAmount = (float)(chartarget.currentHP - BaseUnitdmg) / (float)chartarget.AjustedStats.HP;
            TargetOrangeLifeBar.fillAmount = (float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP;
        }

        if (CheckifInRange(unit, target) || target.GetSkill(38) || target.GetSkill(77) || target.GetSkill(122)) //Spite, Caelum General, Advanced Machinery
        {
            if (doubleattacker == target)
            {
                if (tripleattack)
                {
                    UnitGreenLifebar.fillAmount = (float)(charunit.currentHP - BaseTargetdmg * 3) / (float)charunit.AjustedStats.HP;
                    UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
                }
                else
                {
                    UnitGreenLifebar.fillAmount = (float)(charunit.currentHP - BaseTargetdmg * 2) / (float)charunit.AjustedStats.HP;
                    UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
                }
            }

            else
            {
                UnitGreenLifebar.fillAmount = (float)(charunit.currentHP - BaseTargetdmg) / (float)charunit.AjustedStats.HP;
                UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
            }
        }
        else
        {
            UnitGreenLifebar.fillAmount = (float)(charunit.currentHP - 0) / (float)charunit.AjustedStats.HP;
            UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
        }
    }

    public void initializeHealingWindows(UnitScript unit, UnitScript target)
    {
        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.UnitCharacteristics;
        AttackWindowGO.SetActive(true);
        AllStatsSkillBonus Unitstatbonus = unit.GetStatSkillBonus(target, false);

        int FinalHealingdmg = CalculateHealing(unit, Unitstatbonus);


        SetupCombatHUD(unit.gameObject, true, true, (int)Mathf.Max(charunit.currentHP, 0f), false, FinalHealingdmg + "", "100%", "-", true);

        SetupCombatHUD(target.gameObject, false, true, (int)Mathf.Min(Mathf.Max(chartarget.currentHP + FinalHealingdmg, 0f), chartarget.AjustedStats.HP));

        TargetGreenLifebar.fillAmount = Mathf.Min((float)(chartarget.currentHP + FinalHealingdmg) / (float)chartarget.AjustedStats.HP, 1f);
        TargetOrangeLifeBar.fillAmount = (float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP;

        UnitGreenLifebar.fillAmount = (float)(charunit.currentHP - 0) / (float)charunit.AjustedStats.HP;
        UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
    }

    public void initializeSkillWindow(UnitScript unit, GameObject target, Skill command)
    {

        Character charunit = unit.UnitCharacteristics;

        if (command.ID == 47) //Transfuse
        {
            TransferCommandWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 48) //Motivate
        {
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 49) //Swap
        {
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 50) //Reinvigorate
        {
            ReinvigorateWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 51) // Jump
        {
            WallTargettingWindow(unit, target);
        }
        else if (command.ID == 52) // Fortify
        {
            WallTargettingWindow(unit, unit.UnitCharacteristics.currentTile.gameObject, "Fortification");
        }
        else if (command.ID == 53) // Smoke Bomb
        {
            WallTargettingWindow(unit, unit.UnitCharacteristics.currentTile.gameObject, "Fog");
        }
        else if (command.ID == 54) // Chakra
        {
            List<int> Skillvalues = DataScript.instance.SkillList[54].SkillValues;
            float multiplier = unit.GetComponent<UnitScript>().GetSkillLevelMultiplier(54);
            float HealRatio = (Skillvalues[0] / 100f * multiplier);
            int healthrestored = (int)((charunit.AjustedStats.HP - charunit.currentHP) * HealRatio);
            SelfHealCommandWindow(unit, healthrestored, unit.GetComponent<UnitScript>().GetFirstWeapon().Currentuses);
        }
        else if (command.ID == 56) // Copy
        {
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }

        else if (command.ID == 59) // RainDance
        {
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }

        else if (command.ID == 60) // SunDance
        {
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 70) //Blade Conversion
        {
            BladeConversionCommandWindow(unit);
        }
        else if (command.ID == 71) //Blade Sacrifice
        {
            BladeSacrificeCommandWindow(unit);
        }
        else if (command.ID == 76) // Taunt
        {
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 79) // Break
        {
            BreakCommandWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 81) //Hook
        {
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 82) //Throw
        {
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 84) // Reverse Blade Technique
        {
            int healthrestored = (int)(charunit.AjustedStats.HP - charunit.currentHP);
            SelfHealCommandWindow(unit, healthrestored, unit.GetFirstWeapon().Maxuses);
        }
        else if (command.ID == 88) //Cure
        {
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 91) // All In
        {
            int healthrestored = (int)(-(charunit.currentHP - 1));
            SelfHealCommandWindow(unit, healthrestored, unit.GetFirstWeapon().Currentuses);
        }
        else if (command.ID == 96) // Power Transfer
        {
            target = unit.GetBattallionLeader();
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }
        else if (command.ID == 114) // Study    
        {
            BasicCommandWindow(unit, target.GetComponent<UnitScript>());
        }
    }


    private void BasicCommandWindow(UnitScript unit, UnitScript target)
    {




        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.UnitCharacteristics;
        AttackWindowGO.SetActive(true);

        SetupCombatHUD(unit.gameObject, true, true, charunit.currentHP);
        SetupCombatHUD(target.gameObject, false, true, chartarget.currentHP);

        TargetGreenLifebar.fillAmount = Mathf.Max((float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP, 1f);
        TargetOrangeLifeBar.fillAmount = (float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP;

        UnitGreenLifebar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
        UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
    }

    private void BreakCommandWindow(UnitScript unit, UnitScript target)
    {

        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.UnitCharacteristics;
        AttackWindowGO.SetActive(true);

        SetupCombatHUD(unit.gameObject, true, true, charunit.currentHP);

        int lostdurability = (int)Mathf.Max(1, charunit.AjustedStats.Strength / (target.GetFirstWeapon().Grade));

        int remainingdurability = (int)Mathf.Max(target.GetFirstWeapon().Currentuses - lostdurability, 0);

        SetupCombatHUD(target.gameObject, false, true, chartarget.currentHP, false, "", "-", "-", false, remainingdurability);

        TargetGreenLifebar.fillAmount = Mathf.Max((float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP, 1f);
        TargetOrangeLifeBar.fillAmount = (float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP;

        UnitGreenLifebar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
        UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
    }

    private void SelfHealCommandWindow(UnitScript unit, int healthrestored, int newbladeuse)
    {
        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.GetComponent<UnitScript>().UnitCharacteristics;
        AttackWindowGO.SetActive(true);



        SetupCombatHUD(unit.gameObject, true, true, (int)Mathf.Min(Mathf.Max(charunit.currentHP + healthrestored, 0f), charunit.AjustedStats.HP), false, healthrestored + "", "-", "-", true);
        SetupCombatHUD(target, false, true, 0, true);


        string unitweapontxt = "";

        equipment unitweapon = unit.GetFirstWeapon();

        unitweapontxt = GetWeaponSpriteString(unitweapon.type.ToLower());

        string colorstring = " ";
        if (newbladeuse > unitweapon.Currentuses)
        {
            colorstring = " <color=green>";
        }
        else if (newbladeuse < unitweapon.Currentuses)
        {
            colorstring = " <color=red>";
        }

        unitweapontxt += " " + unitweapon.Name + colorstring + newbladeuse + "</color>/" + unitweapon.Maxuses;

        UnitWeapon.text = unitweapontxt;

        TargetGreenLifebar.fillAmount = 1f;
        TargetOrangeLifeBar.fillAmount = 1f;

        UnitGreenLifebar.fillAmount = Mathf.Min((float)(charunit.currentHP + healthrestored) / (float)charunit.AjustedStats.HP, 1f);
        UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
    }

    private void BladeConversionCommandWindow(UnitScript unit)
    {
        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.GetComponent<UnitScript>().UnitCharacteristics;
        AttackWindowGO.SetActive(true);
        List<int> Skillvalues = DataScript.instance.SkillList[70].SkillValues;
        float multiplier = unit.GetSkillLevelMultiplier(70);
        float Ratio = (Skillvalues[0] / 100f * multiplier);
        int healthrestored = (int)Mathf.Min((charunit.AjustedStats.HP - charunit.currentHP), charunit.AjustedStats.HP * Ratio);

        SetupCombatHUD(unit.gameObject, true, true, (int)Mathf.Min(Mathf.Max(charunit.currentHP + healthrestored, 0f), charunit.AjustedStats.HP), false, healthrestored + "", "-", "-", true);
        SetupCombatHUD(target, false, true, 0, true);

        string unitweapontxt = "";

        equipment unitweapon = unit.GetFirstWeapon();

        unitweapontxt = GetWeaponSpriteString(unitweapon.type.ToLower());



        unitweapontxt += " " + unitweapon.Name + " <color=red>0</color>/" + unitweapon.Maxuses;

        UnitWeapon.text = unitweapontxt;

        TargetGreenLifebar.fillAmount = 1f;
        TargetOrangeLifeBar.fillAmount = 1f;

        UnitGreenLifebar.fillAmount = Mathf.Min((float)(charunit.currentHP + healthrestored) / (float)charunit.AjustedStats.HP, 1f);
        UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
    }

    private void BladeSacrificeCommandWindow(UnitScript unit)
    {
        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.GetComponent<UnitScript>().UnitCharacteristics;
        AttackWindowGO.SetActive(true);
        List<int> Skillvalues = DataScript.instance.SkillList[71].SkillValues;
        float multiplier = unit.GetSkillLevelMultiplier(71);
        float Ratio = (Skillvalues[0] / 100f * multiplier);
        int healthlost = (int)Mathf.Min(charunit.currentHP - 1, charunit.AjustedStats.HP * Ratio);


        SetupCombatHUD(unit.gameObject, true, true, (int)Mathf.Min(Mathf.Max(charunit.currentHP - healthlost, 0f), charunit.AjustedStats.HP), false, healthlost + "");
        SetupCombatHUD(target, false, true, 0, true);



        string unitweapontxt = "";

        equipment unitweapon = unit.GetFirstWeapon();

        unitweapontxt = GetWeaponSpriteString(unitweapon.type.ToLower());



        unitweapontxt += " " + unitweapon.Name + " <color=green>" + unitweapon.Maxuses + "</color>/" + unitweapon.Maxuses;

        UnitWeapon.text = unitweapontxt;

        TargetGreenLifebar.fillAmount = 1f;
        TargetOrangeLifeBar.fillAmount = 1f;

        UnitGreenLifebar.fillAmount = Mathf.Min((float)(charunit.currentHP - healthlost) / (float)charunit.AjustedStats.HP, 1f);
        UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
    }

    private void ReinvigorateWindow(UnitScript unit, UnitScript target)
    {
        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.UnitCharacteristics;
        AttackWindowGO.SetActive(true);

        SetupCombatHUD(unit.gameObject, true, true, charunit.currentHP);
        SetupCombatHUD(target.gameObject, false, true, chartarget.currentHP);



        string targetweapontxt = "";

        equipment targetweapon = target.GetFirstWeapon();

        targetweapontxt = GetWeaponSpriteString(targetweapon.type.ToLower());




        if (targetweapon.Currentuses < targetweapon.Maxuses)
        {
            targetweapontxt += " " + targetweapon.Name + " <color=green>" + (targetweapon.Currentuses + 1) + "</color>/" + targetweapon.Maxuses;
        }
        else
        {
            targetweapontxt += " " + targetweapon.Name + " " + targetweapon.Currentuses + "/" + targetweapon.Maxuses;
        }


        TargetWeapon.text = targetweapontxt;

        TargetGreenLifebar.fillAmount = Mathf.Max((float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP, 1f);
        TargetOrangeLifeBar.fillAmount = (float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP;

        UnitGreenLifebar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
        UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
    }



    private void WallTargettingWindow(UnitScript unit, GameObject target, string change = "")
    {
        Character charunit = unit.UnitCharacteristics;
        GridSquareScript Walltarget = target.GetComponent<GridSquareScript>();
        AttackWindowGO.SetActive(true);


        SetupCombatHUD(unit.gameObject, true, true, charunit.currentHP);
        SetupCombatHUD(target, false, true, 0, false);



        string TargetText = "\n";

        if (Walltarget.type != "")
        {
            TargetNameTMP.text = Walltarget.type;
            TargetText += Walltarget.type + "\n";
        }
        else if (Walltarget.isstairs)
        {
            TargetNameTMP.text = "Stairs";
            TargetText += "Stairs\n";
        }
        else if (Walltarget.isobstacle)
        {
            if (Walltarget.IsPit)
            {
                TargetNameTMP.text = "Pit";
                TargetText += "Pit\n";
            }
            else
            {
                TargetNameTMP.text = "Wall";
                TargetText += "Wall\n";
            }

        }
        else
        {
            TargetNameTMP.text = "Ground";
            TargetText += "Ground\n";
        }

        if (TargetTelekinesis.activeSelf)
        {
            TargetTelekinesis.SetActive(false);
        }

        TargetWeapon.text = " ";

        TargetTileTMP.text = "";




        if (change != "")
        {
            TargetText += "->" + change + "\n";
        }

        targetAttackText.text = TargetText;

        TargetGreenLifebar.fillAmount = 1f;
        TargetOrangeLifeBar.fillAmount = 1f;

        UnitGreenLifebar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
        UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
    }

    private void TransferCommandWindow(UnitScript unit, UnitScript target)
    {
        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.UnitCharacteristics;
        AttackWindowGO.SetActive(true);



        float unithealthpercent = (float)((float)charunit.currentHP / (float)charunit.AjustedStats.HP);
        float targethealthpercent = (float)((float)chartarget.currentHP / (float)chartarget.AjustedStats.HP);

        if (unithealthpercent > targethealthpercent)
        {

            int unithealthlost = charunit.currentHP - (int)(targethealthpercent * charunit.AjustedStats.HP);

            int targethealthgained = (int)(unithealthpercent * chartarget.AjustedStats.HP) - chartarget.currentHP;

            SetupCombatHUD(unit.gameObject, true, true, (int)(unithealthpercent * chartarget.AjustedStats.HP));
            SetupCombatHUD(target.gameObject, false, true, (int)(unithealthpercent * chartarget.AjustedStats.HP));

            TargetGreenLifebar.fillAmount = Mathf.Min((float)(chartarget.currentHP + targethealthgained) / (float)chartarget.AjustedStats.HP, 1f);
            TargetOrangeLifeBar.fillAmount = (float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP;

            UnitGreenLifebar.fillAmount = (float)(charunit.currentHP - unithealthlost) / (float)charunit.AjustedStats.HP;
            UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;
        }
        else
        {
            int unithealthgained = (int)(targethealthpercent * charunit.AjustedStats.HP) - charunit.currentHP;

            int targethealthlost = chartarget.currentHP - (int)(unithealthpercent * chartarget.AjustedStats.HP);

            SetupCombatHUD(unit.gameObject, true, true, (int)(unithealthpercent * chartarget.AjustedStats.HP));
            SetupCombatHUD(target.gameObject, false, true, (int)(unithealthpercent * chartarget.AjustedStats.HP));


            TargetGreenLifebar.fillAmount = Mathf.Min((float)(chartarget.currentHP - targethealthlost) / (float)chartarget.AjustedStats.HP, 1f);
            TargetOrangeLifeBar.fillAmount = (float)(chartarget.currentHP) / (float)chartarget.AjustedStats.HP;

            UnitGreenLifebar.fillAmount = (float)(charunit.currentHP + unithealthgained) / (float)charunit.AjustedStats.HP;
            UnitOrangeLifeBar.fillAmount = (float)(charunit.currentHP) / (float)charunit.AjustedStats.HP;

        }


    }

    private void SetupCombatHUD(GameObject GOToUse, bool isUnit, bool isnormalUnit, int hptoshow, bool isnull = false, string dmgorhealing = "-", string hit = "-", string crit = "-", bool ishealing = false, int targetdurabilityaftereffect = -1)
    {
        AttackWindowGO.SetActive(true);


        if (isnull)
        {
            GameObject TelekinesisGOToUse = null;
            TextMeshProUGUI weapontext = null;
            TextMeshProUGUI nametext = null;
            TextMeshProUGUI tiletext = null;
            TextMeshProUGUI MainText = null;
            TextMeshProUGUI HPText = null;
            if (isUnit)
            {
                unitSprite.sprite = EmptySprite;
                TelekinesisGOToUse = UnitTelekinesis;
                weapontext = UnitWeapon;
                nametext = UnitNameTMP;
                tiletext = UnitTileTMP;
                MainText = unitAttackText;
                HPText = UnitHPTMP;
            }
            else
            {
                targetSprite.sprite = EmptySprite;
                TelekinesisGOToUse = TargetTelekinesis;
                weapontext = TargetWeapon;
                nametext = TargetNameTMP;
                tiletext = TargetTileTMP;
                MainText = targetAttackText;
                HPText = TargetHPTMP;
            }
            weapontext.text = "";
            nametext.text = "";
            tiletext.text = "";
            MainText.text = "";
            HPText.text = "";

            return;
        }

        Character character = GOToUse.GetComponent<UnitScript>().UnitCharacteristics;




        if (isnormalUnit)
        {

            Sprite spriteToUse = null;
            if (character.affiliation.ToLower() == "playable")
            {
                spriteToUse = DataScript.instance.DialogueCharacterList[character.ID].Portrait;
            }
            else if (character.affiliation.ToLower() == "breakable")
            {
                spriteToUse = EmptySprite;
            }
            else if (character.enemyStats.PlayableSpriteID > 0)
            {
                spriteToUse = DataScript.instance.DialogueCharacterList[character.enemyStats.PlayableSpriteID].Portrait;
            }
            else
            {

                spriteToUse = DataScript.instance.EnemySprites[character.enemyStats.SpriteID];
            }

            GameObject TelekinesisGOToUse = null;
            TextMeshProUGUI weapontext = null;
            TextMeshProUGUI nametext = null;
            TextMeshProUGUI tiletext = null;
            TextMeshProUGUI MainText = null;
            TextMeshProUGUI HPText = null;

            if (isUnit)
            {
                unitSprite.sprite = spriteToUse;
                TelekinesisGOToUse = UnitTelekinesis;
                weapontext = UnitWeapon;
                nametext = UnitNameTMP;
                tiletext = UnitTileTMP;
                MainText = unitAttackText;
                HPText = UnitHPTMP;
            }
            else
            {
                targetSprite.sprite = spriteToUse;
                TelekinesisGOToUse = TargetTelekinesis;
                weapontext = TargetWeapon;
                nametext = TargetNameTMP;
                tiletext = TargetTileTMP;
                MainText = targetAttackText;
                HPText = TargetHPTMP;
            }


            string weapontxt = "";

            equipment weapon = GOToUse.GetComponent<UnitScript>().GetFirstWeapon();

            weapontxt = GetWeaponSpriteString(weapon.type.ToLower());



            if (character.telekinesisactivated && !TelekinesisGOToUse.activeSelf)
            {
                TelekinesisGOToUse.SetActive(true);
            }

            if (!character.telekinesisactivated && TelekinesisGOToUse.activeSelf)
            {
                TelekinesisGOToUse.SetActive(false);
            }


            int durabilitytouse = weapon.Currentuses;

            if (targetdurabilityaftereffect != -1)
            {
                durabilitytouse = targetdurabilityaftereffect;
            }

            weapontext.text = weapontxt + " " + weapon.Name + " " + durabilitytouse + "/" + weapon.Maxuses; ;
            nametext.text = character.name;
            if (character.currentTile.type != "")
            {
                tiletext.text = character.currentTile.type + " ";
            }
            else
            {
                tiletext.text = "Ground ";
            }
            tiletext.text += character.currentTile.elevation;

            HPText.text = character.currentHP + " > " + hptoshow;

            string MainTextstring = "";
            if (ishealing)
            {
                MainTextstring += "Healing : " + dmgorhealing + "\n";
            }
            else
            {
                MainTextstring += "Dmg : " + dmgorhealing + "\n";
            }
            MainTextstring += "Hit : " + hit + "\n";
            MainTextstring += "Crit : " + crit + "\n";

            MainText.text = MainTextstring;


        }
        else
        {
            if (isUnit)
            {
                unitSprite.sprite = EmptySprite;
            }
            else
            {
                targetSprite.sprite = EmptySprite;
            }

        }
    }

    /// <summary>
    /// Can Unit be Attacked by Target
    /// </summary>
    /// <param name="unit"></param>
    /// <param name="target"></param>
    /// <returns></returns>
    public bool CheckifInRange(UnitScript unit, UnitScript target, GridSquareScript positionForUnit = null, GridSquareScript positionForTarget = null)
    {
        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.UnitCharacteristics;

        GridSquareScript tiletouseForUnit = positionForUnit;
        if (tiletouseForUnit == null)
        {
            tiletouseForUnit = charunit.currentTile;
        }
        GridSquareScript tiletouseForTarget = positionForTarget;
        if (tiletouseForTarget == null)
        {
            tiletouseForTarget = chartarget.currentTile;
        }

#if UNITY_EDITOR
        if (DataScript.instance == null) // for fight simulator use, inaccessible during gameplay
        {
            return true;
        }
#endif
        int Distance = (int)(Mathf.Abs(tiletouseForTarget.GridCoordinates.x - tiletouseForUnit.GridCoordinates.x) + Mathf.Abs(tiletouseForTarget.GridCoordinates.y - tiletouseForUnit.GridCoordinates.y));
        (int range, bool melee) = target.GetRangeAndMele();
        if (Distance <= 1)
        {
            if (!melee)
            {
                return false;
            }
        }
        else if (Distance > range)
        {
            return false;
        }
        return true;


    }

    public (List<int>, int, int, List<int>, List<int>, List<int>, List<int>) ApplyDamage(UnitScript unit, UnitScript target, bool unitalreadyattacked, bool ishealing, bool isbossdamage = false, bool AttackIntercepted = false, bool IsIntercepter = false)
    {

        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.UnitCharacteristics;
        List<int> levelup = null;
        List<int> Damagelist = new List<int>();
        List<int> UnitSkillTriggers = new List<int>();
        List<int> TargetSkillTriggers = new List<int>();

        // Calculate a first time, we then recalculate them in case of a double or a triple attack

        AllStatsSkillBonus UnitStatBonus = unit.GetStatSkillBonus(target, true, UnitSkillTriggers);
        AllStatsSkillBonus TargetStatBonus = target.GetStatSkillBonus(unit, true, TargetSkillTriggers);


        int exp = 1;
        if (!ishealing)
        {
            (UnitScript doubleattacker, bool tripleattack) = CalculatedoubleAttack(unit, target, UnitStatBonus, TargetStatBonus);

            bool inrange = CheckifInRange(unit, target) || target.GetSkill(38) || target.GetSkill(77) || target.GetSkill(122);//spite, Caelum General, Advanced Machinery

            int unithitrate = CalculateHit(unit, target, UnitStatBonus, TargetStatBonus);


            int unitdamage = CalculateDamage(unit, UnitStatBonus, target, TargetStatBonus);


            int unitcrit = CalculateCrit(unit, target, UnitStatBonus, TargetStatBonus);

            List<int> numberofhits = new List<int>();

            int finaldamage = 0;


            if (isbossdamage)
            {
                int totaldamage = 0;

                if (unit.GetComponent<RandomScript>().GetHitValue(unithitrate) < unithitrate)
                {
                    numberofhits.Add(1);

                    if (AttackIntercepted)
                    {
                        if (IsIntercepter)
                        {
                            totaldamage += (int)(DamageReductionForIntercepter * unitdamage);
                            Damagelist.Add((int)(DamageReductionForIntercepter * unitdamage));
                        }
                        else
                        {
                            totaldamage += (int)(DamageReductionWhenIntercepted * unitdamage);
                            Damagelist.Add((int)(DamageReductionWhenIntercepted * unitdamage));
                        }
                    }
                    else
                    {
                        totaldamage += unitdamage;
                        Damagelist.Add(unitdamage);
                    }



                    AffectDamage(unit, target, totaldamage, false, UnitSkillTriggers, TargetSkillTriggers);

                    OnDamageEffect(unit, totaldamage, false, isbossdamage, UnitSkillTriggers, UnitStatBonus);
                    finaldamage = unitdamage;



                    if (chartarget.currentHP <= 0)
                    {
                        unit.IncreaseUnitsKilled();
                    }
                }
                else
                {
                    numberofhits.Add(-1);
                }
                LogAttack(charunit, chartarget, numberofhits, false);
                return (numberofhits, finaldamage, 0, levelup, Damagelist, UnitSkillTriggers, TargetSkillTriggers);
            }


            int targethitrate = CalculateHit(target, unit, TargetStatBonus, UnitStatBonus);

            int targetdamage = CalculateDamage(target, TargetStatBonus, unit, UnitStatBonus);

            int targetcrit = CalculateCrit(target, unit, TargetStatBonus, UnitStatBonus);

            if (!unitalreadyattacked)
            {
                int totaldamage = 0;
                (numberofhits, totaldamage) = CalculateIfAttackHit(unit, target, numberofhits, unithitrate, unitcrit, unitdamage, totaldamage, Damagelist, UnitStatBonus, TargetStatBonus);
                if (doubleattacker == unit)
                {
                    if (tripleattack)
                    {
                        UnitStatBonus = unit.GetStatSkillBonus(target, true, UnitSkillTriggers);
                        TargetStatBonus = target.GetStatSkillBonus(unit, true, TargetSkillTriggers);
                        (numberofhits, totaldamage) = CalculateIfAttackHit(unit, target, numberofhits, unithitrate, unitcrit, unitdamage, totaldamage, Damagelist, UnitStatBonus, TargetStatBonus);


                    }
                    UnitStatBonus = unit.GetStatSkillBonus(target, true, UnitSkillTriggers);
                    TargetStatBonus = target.GetStatSkillBonus(unit, true, TargetSkillTriggers);
                    (numberofhits, totaldamage) = CalculateIfAttackHit(unit, target, numberofhits, unithitrate, unitcrit, unitdamage, totaldamage, Damagelist, UnitStatBonus, TargetStatBonus);

                }



                bool iscritical = false;
                foreach (int hit in numberofhits)
                {
                    if (hit == 2)
                    {
                        iscritical = true;
                    }
                }

                AffectDamage(unit, target, totaldamage, iscritical, UnitSkillTriggers, TargetSkillTriggers);

                OnDamageEffect(unit, totaldamage, false, isbossdamage, UnitSkillTriggers, UnitStatBonus);
                finaldamage = unitdamage;

                bool diddamage = false;
                foreach (int damage in Damagelist)
                {
                    if (damage >= 0)
                    {
                        diddamage = true;
                    }
                }


                if (charunit.currentHP > 0 && charunit.affiliation == "playable")
                {
                    (exp, levelup) = AwardExp(unit, target, false, !diddamage);
                }
                LogAttack(charunit, chartarget, numberofhits, false);
            }
            else
            {
                //enemy attack

                int totaldamage = 0;

                if (chartarget.currentHP > 0)
                {
                    (numberofhits, totaldamage) = CalculateIfAttackHit(target, unit, numberofhits, targethitrate, targetcrit, targetdamage, totaldamage, Damagelist, TargetStatBonus, UnitStatBonus);

                    if (doubleattacker == target)
                    {
                        if (tripleattack)
                        {
                            UnitStatBonus = unit.GetStatSkillBonus(target, true, UnitSkillTriggers);
                            TargetStatBonus = unit.GetStatSkillBonus(unit, true, TargetSkillTriggers);
                            (numberofhits, totaldamage) = CalculateIfAttackHit(target, unit, numberofhits, targethitrate, targetcrit, targetdamage, totaldamage, Damagelist, TargetStatBonus, UnitStatBonus);


                        }
                        UnitStatBonus = unit.GetStatSkillBonus(target, true, UnitSkillTriggers);
                        TargetStatBonus = target.GetStatSkillBonus(unit, true, TargetSkillTriggers);
                        (numberofhits, totaldamage) = CalculateIfAttackHit(target, unit, numberofhits, targethitrate, targetcrit, targetdamage, totaldamage, Damagelist, TargetStatBonus, UnitStatBonus);

                    }



                    bool iscritical = false;
                    foreach (int hit in numberofhits)
                    {
                        if (hit == 2)
                        {
                            iscritical = true;
                        }
                    }

                    AffectDamage(target, unit, totaldamage, iscritical, TargetSkillTriggers, UnitSkillTriggers);
                    OnDamageEffect(target, targetdamage, false, isbossdamage, TargetSkillTriggers, TargetStatBonus);
                    finaldamage = targetdamage;
                }
                if (chartarget.currentHP > 0 && chartarget.affiliation == "playable")
                {

                    bool diddamage = false;
                    foreach (int damage in Damagelist)
                    {
                        if (damage >= 0)
                        {
                            diddamage = true;
                        }
                    }

                    (exp, levelup) = AwardExp(target, unit, false, !diddamage);
                }
                LogAttack(chartarget, charunit, numberofhits, false);
            }

            if (chartarget.currentHP <= 0)
            {
                unit.IncreaseUnitsKilled();
            }
            if (charunit.currentHP <= 0)
            {
                target.IncreaseUnitsKilled();
            }

            return (numberofhits, finaldamage, exp, levelup, Damagelist, UnitSkillTriggers, TargetSkillTriggers);
        }
        //healing
        else
        {
            bool inrange = CheckifInRange(unit, target) || target.GetSkill(38) || target.GetSkill(77) || target.GetSkill(122); //Spite, Caelum General, Advanced Machinery
            int unitdamage = (int)Mathf.Min(CalculateHealing(unit, UnitStatBonus), chartarget.AjustedStats.HP - chartarget.currentHP);
            List<int> numberofhits = new List<int>() { 1 };

            int finaldamage = 0;

            if (!unitalreadyattacked)
            {
                if (unitdamage + chartarget.currentHP > chartarget.AjustedStats.HP)
                {
                    unitdamage = (int)chartarget.AjustedStats.HP - chartarget.currentHP;
                }
                chartarget.currentHP += unitdamage;
                SpawnTextPopup(unitdamage + "", true, false, target.gameObject);
                Damagelist.Add(unitdamage);
                OnDamageEffect(unit, unitdamage, true, isbossdamage, UnitSkillTriggers, UnitStatBonus);
                finaldamage = unitdamage;
            }
            else
            {
                //When healing the other does nothing
                numberofhits = new List<int>() { 1 };
                finaldamage = 0;
            }
            if (charunit.currentHP > 0 && (chartarget.affiliation == "playable" || (chartarget.affiliation == "other" && !chartarget.attacksfriends)) && charunit.affiliation == "playable")
            {
                (exp, levelup) = AwardExp(unit, target, true);
            }
            if (chartarget.affiliation == "other" && charunit.affiliation == "playable")
            {
                exp = 0;
            }
            LogAttack(charunit, chartarget, numberofhits, true);
            return (numberofhits, finaldamage, exp, levelup, Damagelist, UnitSkillTriggers, TargetSkillTriggers);
        }

    }

    private void LogAttack(Character AttackerChar, Character DefenderChar, List<int> numberofhits, bool ishealing)
    {
        if (ishealing)
        {
            if (AttackerChar.affiliation.ToLower() == "playable")
            {
                InfoLogger.instance.AddAttack(AttackerChar.ID, true, false, 1, 0, 0, false, false);
            }
            if (DefenderChar.affiliation.ToLower() == "playable")
            {
                InfoLogger.instance.AddDefense(DefenderChar.ID, true, 0, 0);
            }
        }
        else
        {
            if (AttackerChar.affiliation.ToLower() == "playable")
            {
                int truenumberofhits = 0;
                int numberofmisses = 0;
                int numberofcrits = 0;
                foreach (int hit in numberofhits)
                {
                    if (hit > 0)
                    {
                        truenumberofhits++;
                    }
                    else
                    {
                        numberofmisses++;
                    }
                    if (hit == 2)
                    {
                        numberofcrits++;
                    }
                }



                InfoLogger.instance.AddAttack(AttackerChar.ID, false, DefenderChar.currentHP <= 0, truenumberofhits, numberofmisses, numberofcrits, numberofhits.Count == 2, numberofhits.Count == 3);
            }
            if (DefenderChar.affiliation.ToLower() == "playable")
            {

                int numberofhitstaken = 0;
                int numberofdodges = 0;
                foreach (int hit in numberofhits)
                {
                    if (hit > 0)
                    {
                        numberofhitstaken++;
                    }
                    else
                    {
                        numberofdodges++;
                    }

                }

                InfoLogger.instance.AddDefense(DefenderChar.ID, false, numberofhitstaken, numberofdodges);
            }
        }
    }

    private (List<int>, int) CalculateIfAttackHit(UnitScript unit, UnitScript target, List<int> numberofhits, int unithitrate, int unitcrit, int unitdamage, int totaldamage, List<int> Damagelist, AllStatsSkillBonus AttackerStatBonus, AllStatsSkillBonus TargetStatBonus)
    {

        if (unit.GetComponent<RandomScript>().GetHitValue(unithitrate) < unithitrate)
        {



            int damagetoaddtolist = -1;

            equipment weapon = unit.GetFirstWeapon();

            int LuckMod = unit.GetTriggerLuckModificator();

            if (weapon.type.ToLower() == "dagger")
            {
                int personnalityvalue = unit.GetComponent<RandomScript>().GetPersonalityValue(0);
                float variation = 0.5f;
                if (weapon.Modifier != null && weapon.Modifier.ToLower() == "tricky")
                {
                    variation = 0.75f;
                }
                if (personnalityvalue <= 50 + LuckMod)
                {
                    unitdamage = (int)((float)(unitdamage) * (1f + variation));
                    if (weapon.Modifier != null && weapon.Modifier.ToLower() == "deadly")
                    {
                        unitcrit += 10;
                    }
                }
                else
                {
                    unitdamage = (int)((float)(unitdamage) * (1f - variation));
                    if (weapon.Modifier != null && weapon.Modifier.ToLower() == "deadly")
                    {
                        unitcrit -= 10;
                    }
                }
            }

            // calculating critical
            if (unit.GetSkill(109)) //Risky Bet
            {
                numberofhits.Add(2);
                totaldamage += unitdamage * 3;
                damagetoaddtolist = unitdamage * 3;
            }
            else if (unit.GetSkill(109)) //Risky Bet
            {
                numberofhits.Add(1);
                totaldamage += 0;
                damagetoaddtolist = 0;
            }
            else
            {
                numberofhits.Add(1);
                totaldamage += unitdamage;
                damagetoaddtolist = unitdamage;
            }



            if (weapon.type.ToLower() == "scythe")
            {
                DealScytheDamage(unit, target, AttackerStatBonus);
            }

            Damagelist.Add(damagetoaddtolist);
        }
        else
        {
            numberofhits.Add(-1);
        }
        return (numberofhits, totaldamage);
    }

    private void AffectDamage(UnitScript Attacker, UnitScript target, int damage, bool iscrit, List<int> AttackerSkillTriggers, List<int> DefenderSkillTriggers)// oneforall active, unyieldingactive
    {
        Character charTarget = target.UnitCharacteristics;



        List<GameObject> activelist = new List<GameObject>();
        TurnManger TM = TurnManger.instance;
        if (TM != null)
        {
            if (charTarget.affiliation == "playable")
            {
                activelist = TM.playableunitGO;
            }
            else if (charTarget.affiliation == "enemy")
            {
                activelist = TM.enemyunitGO;
            }
            else
            {
                activelist = TM.otherunitsGO;
            }
        }


        //One for All
        Character allforonetransfertarget = null;
        GameObject allforonetransfertargetGO = null;
        foreach (GameObject othertarget in activelist)
        {
            Character charOthertarget = othertarget.GetComponent<UnitScript>().UnitCharacteristics;

            if (othertarget.GetComponent<UnitScript>().GetSkill(40) && ManhattanDistance(charTarget, charOthertarget) <= 2 && othertarget != target) //one for all
            {
                allforonetransfertarget = charOthertarget;
                allforonetransfertargetGO = othertarget;
                break;
            }
        }

        int basehp = charTarget.currentHP;

        if (allforonetransfertarget != null)
        {
            List<int> Skillvalues = DataScript.instance.SkillList[40].SkillValues;
            float multiplier = allforonetransfertargetGO.GetComponent<UnitScript>().GetSkillLevelMultiplier(40);
            float DmgMultiplier = (int)(Skillvalues[0] * multiplier);
            DefenderSkillTriggers.Add(40);
            int transfertargethp = allforonetransfertarget.currentHP;
            target.UnitCharacteristics.currentHP -= (int)(damage * (1f - DmgMultiplier));
            allforonetransfertarget.currentHP -= (int)(damage * DmgMultiplier);
            if (damage == 0)
            {
                SpawnTextPopup("miss", false, iscrit, target.gameObject);

                SpawnTextPopup("miss", false, iscrit, allforonetransfertargetGO);
            }
            else
            {
                SpawnTextPopup((int)(damage * (1f - DmgMultiplier)) + "", false, iscrit, target.gameObject);

                SpawnTextPopup((int)(damage * DmgMultiplier) + "", false, iscrit, allforonetransfertargetGO);
            }

            SurvivalSkillsCheck(allforonetransfertargetGO.GetComponent<UnitScript>(), transfertargethp);

        }
        else
        {
            target.UnitCharacteristics.currentHP -= damage;
            if (damage == 0)
            {
                SpawnTextPopup("miss", false, iscrit, target.gameObject);
            }
            else
            {
                SpawnTextPopup(damage + "", false, iscrit, target.gameObject);
            }


        }

        int SurvivalCheckValue = SurvivalSkillsCheck(target, basehp);
        if (SurvivalCheckValue > 0)
        {
            DefenderSkillTriggers.Add(SurvivalCheckValue);

        }





        if (Attacker.GetSkill(83)) //born to burn
        {
            if (Attacker.UnitCharacteristics.statusEffects.BurnTurns > 0 && charTarget.affiliation != "breakable")
            {
                AttackerSkillTriggers.Add(83);
                charTarget.statusEffects.BurnTurns++;
                SpawnTextPopup("burn", false, false, target.gameObject);
            }
        }

        if (Attacker.GetSkill(85) && charTarget.affiliation != "breakable" && damage != 0) //lightning edge
        {
            AttackerSkillTriggers.Add(85);
            charTarget.statusEffects.ParalyzedTurns++;
            SpawnTextPopup("paralyzed", false, false, target.gameObject);
        }

        if (Attacker.GetSkill(86) && charTarget.affiliation != "breakable" && damage != 0) //blazing edge
        {
            AttackerSkillTriggers.Add(86);
            charTarget.statusEffects.BurnTurns++;
            SpawnTextPopup("burn", false, false, target.gameObject);
        }

        if (Attacker.GetSkill(93) && charTarget.affiliation != "breakable" && damage != 0) //contamination
        {
            AttackerSkillTriggers.Add(93);
            StatusEffects AtatckerStatus = Attacker.UnitCharacteristics.statusEffects;
            StatusEffects TargetStatus = charTarget.statusEffects;
            TargetStatus.BurnTurns += AtatckerStatus.BurnTurns;
            if (TargetStatus.BurnTurns > 0)
            {
                SpawnTextPopup("burn", false, false, target.gameObject);
            }
            TargetStatus.ParalyzedTurns += AtatckerStatus.ParalyzedTurns;
            if (TargetStatus.ParalyzedTurns > 0)
            {
                SpawnTextPopup("paralyzed", false, false, target.gameObject);
            }
            TargetStatus.WeaknessTurns += AtatckerStatus.WeaknessTurns;
            if (TargetStatus.WeaknessTurns > 0)
            {
                SpawnTextPopup("weakness", false, false, target.gameObject);
            }
            TargetStatus.StunTurns += AtatckerStatus.StunTurns;
            if (TargetStatus.StunTurns > 0)
            {
                SpawnTextPopup("stun", false, false, target.gameObject);
            }
            TargetStatus.PowerTurns += AtatckerStatus.PowerTurns;
            if (TargetStatus.PowerTurns > 0)
            {
                SpawnTextPopup("power", true, false, target.gameObject);
            }
            TargetStatus.RegenTurns += AtatckerStatus.RegenTurns;
            if (TargetStatus.RegenTurns > 0)
            {
                SpawnTextPopup("regen", true, false, target.gameObject);
            }
            TargetStatus.AccelerationTurns += AtatckerStatus.AccelerationTurns;
            if (TargetStatus.AccelerationTurns > 0)
            {
                SpawnTextPopup("acceleration", true, false, target.gameObject);
            }
            Attacker.RemoveStatusAilments();
            SpawnTextPopup("cleanse", true, false, Attacker.gameObject);
        }

        if (target.GetSkill(87)) //unphasable
        {
            DefenderSkillTriggers.Add(87);
            target.RemoveStatusAilments();
            SpawnTextPopup("cleanse", true, false, target.gameObject);
        }
    }

    public void SpawnTextPopup(string damage, bool ishealing, bool iscritical, GameObject Character)
    {
        if (DataScript.instance == null)
        {
            return;
        }
        GameObject Textnumber = Instantiate(TextNumberPopup);
        Vector2 gridcoords = Character.GetComponent<UnitScript>().UnitCharacteristics.currentTile.GridCoordinates;
        float characterelevation = Character.GetComponent<UnitScript>().UnitCharacteristics.currentTile.elevation;
        Vector3 wheretospawn = new Vector3(gridcoords.x, characterelevation + 1f, gridcoords.y);
        Textnumber.GetComponent<CombatNumberPopup>().InitializeTMP(damage, wheretospawn, iscritical, ishealing);
    }
    private int SurvivalSkillsCheck(UnitScript unitUS, int previousHP)
    {
        Character unitChar = unitUS.UnitCharacteristics;
        if (unitChar.currentHP <= 0)
        {
            if (previousHP >= unitChar.AjustedStats.HP && unitUS.GetSkill(44))  //unyielding
            {
                unitChar.currentHP = 1;
                unitUS.AddNumber(0, true, "Unyielding");
                return 44;
            }
            if (unitChar.name.ToLower() == "zack" && unitChar.ExamodeClass.remaingExamodeTurns > 0)  //zack examode
            {
                unitChar.currentHP = 1;
                target.GetComponent<UnitScript>().AddNumber(0, true, "Unyielding");
                return 44;
            }
            if (unitUS.GetSkill(97))  //guardian spirit
            {
                List<int> Skillvalues = DataScript.instance.SkillList[97].SkillValues;
                float multiplier = unitUS.GetSkillLevelMultiplier(97);
                int Target = (int)(Skillvalues[0] * multiplier);
                int LuckMod = unitUS.GetTriggerLuckModificator();
                int randomvalue = unitUS.GetComponent<RandomScript>().GetPersonalityValue(Target + LuckMod);
                if (randomvalue <= Target + LuckMod)
                {
                    unitChar.currentHP = 1;
                    unitUS.AddNumber(0, true, "Guardian Spirit");
                    return 97;
                }
            }
            if (unitChar.playableStats.battalion != null && unitChar.playableStats.battalion.ToLower() == "kira")
            {
                GameObject Leader = unitUS.GetBattallionLeader();
                if (Leader != null && Leader.GetComponent<UnitScript>().UnitCharacteristics.ExamodeClass.remaingExamodeTurns > 0)
                {
                    int LuckMod = unitUS.GetTriggerLuckModificator();
                    int randomvalue = unitUS.GetComponent<RandomScript>().GetPersonalityValue(50 + LuckMod);
                    if (randomvalue <= 50 + LuckMod)
                    {
                        unitChar.currentHP = 1;
                        unitUS.AddNumber(0, true, "Kira's Intervention");
                        return 97;
                    }
                }

            }
        }



        return -1;
    }

    private void OnDamageEffect(UnitScript AttackerUS, int DamageDealt, bool healing, bool isBoss, List<int> AttackerSkillTriggers, AllStatsSkillBonus attackerStatBonus) // compassion, invigorating, 
    {

        if (healing)
        {
            if (AttackerUS.GetSkill(30)) // Compassion
            {
                AttackerSkillTriggers.Add(30);
                AttackerUS.AddNumber(Mathf.Min(DamageDealt, (int)AttackerUS.UnitCharacteristics.AjustedStats.HP - AttackerUS.UnitCharacteristics.currentHP), true, "Compassion");
                AttackerUS.UnitCharacteristics.currentHP += DamageDealt;
                if (AttackerUS.UnitCharacteristics.currentHP > AttackerUS.UnitCharacteristics.AjustedStats.HP)
                {
                    AttackerUS.UnitCharacteristics.currentHP = (int)AttackerUS.UnitCharacteristics.AjustedStats.HP;
                }
            }
            if (AttackerUS.GetSkill(34)) // Rebound
            {
                AttackerSkillTriggers.Add(34);
                List<int> Skillvalues = DataScript.instance.SkillList[34].SkillValues;
                float multiplier = AttackerUS.GetSkillLevelMultiplier(34);
                float HealingRatio = (Skillvalues[0] / 100f * multiplier);
                List<GameObject> list = new List<GameObject>();
                if (AttackerUS.UnitCharacteristics.affiliation == "playable")
                {
                    list = FindAnyObjectByType<TurnManger>().playableunitGO;
                }
                else if (AttackerUS.UnitCharacteristics.affiliation == "enemy")
                {
                    list = FindAnyObjectByType<TurnManger>().enemyunitGO;
                }
                else
                {
                    list = FindAnyObjectByType<TurnManger>().otherunitsGO;
                }

                foreach (GameObject unit in list)
                {
                    Character unitchar = unit.GetComponent<UnitScript>().UnitCharacteristics;

                    unit.GetComponent<UnitScript>().AddNumber(Mathf.Min((int)unitchar.AjustedStats.HP - unitchar.currentHP, (int)(DamageDealt * HealingRatio)), true, "Rebound");
                    unitchar.currentHP += (int)(DamageDealt * HealingRatio);
                    if (unitchar.currentHP > unitchar.AjustedStats.HP)
                    {
                        unitchar.currentHP = (int)unitchar.AjustedStats.HP;
                    }
                }
            }
        }
        else
        {
            if (AttackerUS.GetSkill(14)) // Invigorating
            {
                AttackerSkillTriggers.Add(14);
                List<int> Skillvalues = DataScript.instance.SkillList[14].SkillValues;
                float multiplier = AttackerUS.GetSkillLevelMultiplier(14);
                float HealingRatio = (Skillvalues[0] / 100f * multiplier);
                Character AttackerChar = AttackerUS.UnitCharacteristics;
                AttackerUS.AddNumber(Mathf.Min((int)AttackerChar.AjustedStats.HP - AttackerChar.currentHP, (int)(DamageDealt * HealingRatio)), true, "Invigorating");
                AttackerChar.currentHP += (int)(DamageDealt * HealingRatio);
                if (AttackerChar.currentHP > AttackerChar.AjustedStats.HP)
                {
                    AttackerChar.currentHP = (int)AttackerChar.AjustedStats.HP;
                }
            }



        }

        //Durability

        bool DecreaseDurability = true;
        if (AttackerUS.GetSkill(8) || isBoss)//inexhaustible
        {
            DecreaseDurability = false;
        }
        else if (AttackerUS.GetSkill(121))//Dextrous Hands
        {
            int Dexterity = (int)AttackerUS.UnitCharacteristics.AjustedStats.Dexterity + attackerStatBonus.Dexterity;

            List<int> Skillvalues = DataScript.instance.SkillList[120].SkillValues;
            float multiplier = AttackerUS.GetSkillLevelMultiplier(121);
            float divider = (float)(Skillvalues[0] * multiplier);
            int target = (int)(Dexterity / divider);


            int PersonalityValue = AttackerUS.GetComponent<RandomScript>().GetPersonalityValue(target);
            if (PersonalityValue <= target)
            {
                DecreaseDurability = false;
                AttackerSkillTriggers.Add(121);
            }
        }

        if (DecreaseDurability)
        {




            equipment weapon = AttackerUS.GetFirstWeapon();
            if (weapon.Maxuses > 0)
            {
                int DurabilityDamage = 1;
                if (AttackerUS.GetSkill(68))//Violent Misuse
                {
                    AttackerSkillTriggers.Add(68);
                    DurabilityDamage *= 2;
                }
                //Wrath Rain
                if (AttackerUS.UnitCharacteristics.currentTile.RemainingRainTurns > 0 && _WeatherManager.RainType == 4)
                {
                    DurabilityDamage *= 2;
                }
                weapon.Currentuses -= DurabilityDamage;
                if (weapon.Currentuses < 0)
                {
                    weapon.Currentuses = 0;
                }

            }
            if (weapon.Currentuses <= 0)
            {
                AttackerUS.UpdateWeaponModel();
            }
        }
        else
        {
            AttackerSkillTriggers.Add(8);
        }
    }

    private void DealScytheDamage(UnitScript attacker, UnitScript target, AllStatsSkillBonus AttackerStatBonus)
    {
        if (DataScript.instance == null)
        {
            return;
        }
        if (GridScript == null)
        {
            GridScript = GridScript.instance;
        }
        if (GridScript.Grid == null || GridScript.Grid.Count == 0 || GridScript.Grid[0].Count == 0)
        {
            return;
        }

        List<GameObject> targetlist = new List<GameObject>();
        Vector2 position = target.UnitCharacteristics.currentTile.GridCoordinates;
        if (position.x < GridScript.Grid.Count - 1)
        {
            GameObject newunit = GridScript.GetUnit(GridScript.GetTile((int)(position.x + 1), (int)position.y));
            if (newunit != null && newunit != target.gameObject)
            {
                targetlist.Add(newunit);
            }
        }


        if (position.x > 0)
        {
            GameObject newunit = GridScript.GetUnit(GridScript.GetTile((int)(position.x - 1), (int)position.y));
            if (newunit != null && newunit != target.gameObject)
            {
                targetlist.Add(newunit);
            }
        }

        if (position.y < GridScript.Grid[0].Count - 1)
        {
            GameObject newunit = GridScript.GetUnit(GridScript.GetTile((int)position.x, (int)(position.y + 1)));
            if (newunit != null && newunit != target.gameObject)
            {
                targetlist.Add(newunit);
            }
        }


        if (position.y > 0)
        {
            GameObject newunit = GridScript.GetUnit(GridScript.GetTile((int)position.x, (int)(position.y - 1)));
            if (newunit != null && newunit != target.gameObject)
            {
                targetlist.Add(newunit);
            }
        }


        foreach (GameObject potentialtarget in targetlist)
        {

            Character Chartarget = potentialtarget.GetComponent<UnitScript>().UnitCharacteristics;

            int baseHP = Chartarget.currentHP;

            if (Chartarget.affiliation == attacker.UnitCharacteristics.affiliation)
            {
                continue;
            }
            {

                AllStatsSkillBonus PotentialTargetBonus = potentialtarget.GetComponent<UnitScript>().GetStatSkillBonus(attacker, true);

                int damage = CalculateDamage(attacker, AttackerStatBonus, potentialtarget.GetComponent<UnitScript>(), PotentialTargetBonus);

                //Cleaver


                float multiplier = 0.25f;

                if (attacker.GetFirstWeapon().Modifier != null && attacker.GetFirstWeapon().Modifier.ToLower() == "serrated")
                {
                    multiplier *= 2f;
                }

                if (attacker.GetSkill(27))
                {
                    List<int> Skillvalues = DataScript.instance.SkillList[27].SkillValues;
                    float Skillmultiplier = attacker.GetSkillLevelMultiplier(27);
                    float MultiplierSkillBonus = (Skillvalues[0] * Skillmultiplier);
                    multiplier *= MultiplierSkillBonus;
                }
                int truedamage = (int)(damage * multiplier);
                potentialtarget.GetComponent<UnitScript>().AddNumber(truedamage, false, "Scythe");
                Chartarget.currentHP -= truedamage;
            }

            SurvivalSkillsCheck(potentialtarget.GetComponent<UnitScript>(), baseHP);

        }
    }
    public (int, List<int>) AwardExp(UnitScript unit, UnitScript target, bool usingstaff = false, bool noattack = false)
    {
        if (DataScript.instance == null)
        {
            return (0, new List<int>());
        }

        Character charunit = unit.UnitCharacteristics;

        Character chartarget = target.UnitCharacteristics;
        int baseexp = 15;
        if (chartarget.enemyStats != null && chartarget.enemyStats.bossiD > 0)
        {
            baseexp = 30;
        }

        float adjustedexp = baseexp * (1f + (chartarget.level - charunit.level) / expLevelAjustmentFactor);

        if (chartarget.affiliation == "breakable")
        {
            adjustedexp = 5f;
            if (chartarget.currentHP <= 0)
            {
                adjustedexp *= 2f;
            }
        }
        else
        {
            if (usingstaff)
            {
                adjustedexp = 15f;
            }
            if (noattack)
            {
                adjustedexp = 1f;
            }
            if (chartarget.currentHP <= 0)
            {
                adjustedexp *= 2f;
            }
        }








        if (unit.GetSkill(57)) // Crystal Heart
        {
            List<int> Skillvalues = DataScript.instance.SkillList[57].SkillValues;
            float multiplier = unit.GetSkillLevelMultiplier(57);
            float ExpMultiplier = (Skillvalues[1] * multiplier);
            adjustedexp = (adjustedexp * (1f + (ExpMultiplier / 100f)));
        }

        if (unit.GetSkill(72)) // Guardian Spirit
        {
            List<int> Skillvalues = DataScript.instance.SkillList[72].SkillValues;
            float multiplier = unit.GetSkillLevelMultiplier(72);
            float ExpMultiplier = (Skillvalues[1] * multiplier);
            adjustedexp = (adjustedexp * (1f + (ExpMultiplier / 100f)));
        }

        if (unit.GetSkill(73)) // Hero's Heir
        {
            List<int> Skillvalues = DataScript.instance.SkillList[73].SkillValues;
            float multiplier = unit.GetSkillLevelMultiplier(73);
            float ExpMultiplier = (Skillvalues[1] * multiplier);
            adjustedexp = (adjustedexp * (1f + (ExpMultiplier / 100f)));
        }

        if (unit.GetSkill(111)) //Fortune's favor
        {
            List<int> Skillvalues = DataScript.instance.SkillList[111].SkillValues;
            float multiplier = unit.GetSkillLevelMultiplier(111);
            float ExpMultiplier = (Skillvalues[0] * multiplier);
            int luckstat = (int)unit.UnitCharacteristics.AjustedStats.Luck + unit.GetStatSkillBonus(unit, true).Luck;
            adjustedexp = (adjustedexp * (1f + (luckstat * ExpMultiplier / 100f)));
        }

        // Difficulty ajustment
        adjustedexp *= SaveManager.instance.Options._DifficultyOptionsClass.ExpMultiplier;

        if (adjustedexp < 0)
        {
            adjustedexp = 1f;
        }
        if (adjustedexp > 100)
        {
            adjustedexp = 100f;
        }

        charunit.experience += (int)adjustedexp;
        List<int> levelup = new List<int>();
        if (charunit.experience >= 100)
        {
            levelup = unit.LevelUp();
        }

        unit.GainCombatMastery();

        return ((int)adjustedexp, levelup);
    }

    public int CalculateDamage(UnitScript unit, AllStatsSkillBonus UnitSkillBonus, UnitScript target = null, AllStatsSkillBonus TargetSkillBonus = null)
    {

        (int damage, int bonus) = CalculateDamage(unit, false, UnitSkillBonus, target, TargetSkillBonus);

        return damage;

    }


    public (int, int) CalculateDamage(UnitScript unit, bool returnbonuses, AllStatsSkillBonus UnitSkillBonus, UnitScript target = null, AllStatsSkillBonus TargetSkillBonus = null)
    {
        Character charunit = unit.UnitCharacteristics;
        Character chartarget = null;
        GridSquareScript targetTile = null;


        if (GridScript == null)
        {
            GridScript = GridScript.instance;
        }

        if (_WeatherManager == null)
        {

            _WeatherManager = GridScript.GetComponent<WeatherManager>();
        }



        bool IsPrideRainActiveForTarget = false;// Pride Rain


        bool IsPrideRainActiveForUnit = charunit.currentTile.RemainingRainTurns > 0 && _WeatherManager.RainType == 2;


        float baseweapondamage = unit.GetComponent<UnitScript>().GetFirstWeapon().BaseDamage;
        float basestatdamage = charunit.AjustedStats.Strength + UnitSkillBonus.Strength;
        if (IsPrideRainActiveForUnit)
        {
            basestatdamage = charunit.AjustedStats.Defense + UnitSkillBonus.Defense;
        }
        float basestatdef = 0;

        float damagebonus = 0f;

        if (target != null && target.gameObject.activeSelf)
        {

            chartarget = target.UnitCharacteristics;
            targetTile = chartarget.currentTile;

            IsPrideRainActiveForTarget = chartarget.currentTile.RemainingRainTurns > 0 && _WeatherManager.RainType == 2;


            basestatdef = chartarget.AjustedStats.Strength + TargetSkillBonus.Strength;
            if (target.GetSkill(69)) // Redirection
            {
                basestatdef = chartarget.AjustedStats.Resistance + TargetSkillBonus.Resistance;
            }
            if (IsPrideRainActiveForTarget)
            {
                if (target.GetSkill(69)) // Redirection
                {
                    basestatdef = chartarget.AjustedStats.Psyche + TargetSkillBonus.Psyche;
                }
            }


        }
        else
        {
            TargetSkillBonus = new AllStatsSkillBonus();
        }



        if (charunit.telekinesisactivated)
        {
            baseweapondamage = baseweapondamage * 0.75f;

            basestatdamage = charunit.AjustedStats.Psyche + UnitSkillBonus.Psyche;
            if (IsPrideRainActiveForUnit)
            {
                basestatdamage = charunit.AjustedStats.Resistance + UnitSkillBonus.Resistance;
            }

            if (target != null)
            {
                if (target.GetSkill(69)) // Redirection
                {
                    basestatdef = chartarget.AjustedStats.Defense + TargetSkillBonus.Defense;
                }
                else
                {
                    basestatdef = chartarget.AjustedStats.Resistance + TargetSkillBonus.Resistance;
                }
                if (IsPrideRainActiveForTarget)
                {
                    if (target.GetSkill(69)) // Redirection
                    {
                        basestatdef = chartarget.AjustedStats.Strength + TargetSkillBonus.Strength;
                    }
                    else
                    {
                        basestatdef = chartarget.AjustedStats.Psyche + TargetSkillBonus.Psyche;
                    }
                }

            }


        }







        if (unit.GetFirstWeapon().Name.ToLower().Contains("reshine"))
        {
            basestatdamage = charunit.AjustedStats.Psyche + UnitSkillBonus.Psyche;
            if (IsPrideRainActiveForUnit)
            {
                basestatdamage = charunit.AjustedStats.Resistance + UnitSkillBonus.Resistance;
            }


            if (target != null)
            {
                if (IsPrideRainActiveForTarget)
                {
                    basestatdef = Mathf.Min(chartarget.AjustedStats.Strength + TargetSkillBonus.Strength, chartarget.AjustedStats.Psyche + TargetSkillBonus.Psyche);
                }
                else
                {
                    basestatdef = Mathf.Min(chartarget.AjustedStats.Defense + TargetSkillBonus.Defense, chartarget.AjustedStats.Resistance + TargetSkillBonus.Resistance);
                }

            }
        }

        float unitbasedamage = baseweapondamage + basestatdamage;

        int damagebeforebuffsanddefbuffs = (int)unitbasedamage;

        if (unit.GetFirstWeapon().type.ToLower() == "shield" && unit.GetFirstWeapon().Modifier != null && unit.GetFirstWeapon().Modifier.ToLower() == "spiked")
        {
            if (IsPrideRainActiveForUnit)
            {
                unitbasedamage += (charunit.AjustedStats.Strength + UnitSkillBonus.Strength) / 2f;
            }
            else
            {
                unitbasedamage += (charunit.AjustedStats.Defense + UnitSkillBonus.Defense) / 2f;
            }

        }

        if (unit.GetFirstWeapon().type.ToLower() == "greatsword")
        {
            basestatdef = basestatdef - unit.GetFirstWeapon().Grade;
            if (unit.GetFirstWeapon().Modifier != null && unit.GetFirstWeapon().Modifier.ToLower() == "heavyweight")
            {
                basestatdef -= unit.GetFirstWeapon().Grade;
            }
        }
        if (target != null && target.GetFirstWeapon().type.ToLower() == "shield")
        {
            basestatdef += target.GetFirstWeapon().Grade;
        }

        float finaldamagefloat = unitbasedamage - basestatdef;
        if (charunit.telekinesisactivated)
        {
            finaldamagefloat = finaldamagefloat * (1f + (float)UnitSkillBonus.TelekDamage / 100f);
        }
        else
        {
            finaldamagefloat = finaldamagefloat * (1f + (float)UnitSkillBonus.PhysDamage / 100f);
        }
        if (target != null && TargetSkillBonus != null)
        {
            finaldamagefloat = finaldamagefloat * Mathf.Max(0f, (1f - (float)TargetSkillBonus.DamageReduction / 100f));
        }

        // staff deal reduced damage
        if (unit.GetFirstWeapon().type.ToLower() == "staff" && !unit.GetSkill(119)) // I'm a healer, but...
        {
            finaldamagefloat = finaldamagefloat / 2f;
        }

        // dagger modifier deal more damage if enemy has all their HP
        if (unit.GetFirstWeapon().type.ToLower() == "dagger" && unit.GetFirstWeapon().Modifier != null && unit.GetFirstWeapon().Modifier.ToLower() == "hidden")
        {
            if (target != null && chartarget.currentHP >= (int)chartarget.AjustedStats.HP)
            {
                finaldamagefloat = finaldamagefloat * 1.5f;
            }
        }

        // enemies take more dmg when in fire
        if (target != null && targetTile != null && targetTile.type == "Fire")
        {
            finaldamagefloat = finaldamagefloat * 1.1f;
        }

        finaldamagefloat = finaldamagefloat * CalculateRainDamageBonus(unit);

        if (finaldamagefloat < 0)
        {
            finaldamagefloat = 0;
        }

        int finaldamage = (int)finaldamagefloat + UnitSkillBonus.FixedDamageBonus;

        damagebonus = finaldamage - damagebeforebuffsanddefbuffs;

        if (target != null && TargetSkillBonus != null)
        {
            finaldamage = finaldamage - TargetSkillBonus.FixedDamageReduction;
        }


        if (finaldamage < 0)
        {
            finaldamage = 0;
        }

        return (finaldamage, (int)damagebonus);
    }

    public int CalculateHealing(UnitScript unit, AllStatsSkillBonus UnitSkillBonus)
    {
        Character charunit = unit.UnitCharacteristics;

        int baseweapondamage = unit.GetFirstWeapon().BaseDamage;
        int basestatdamage = (int)charunit.AjustedStats.Psyche + UnitSkillBonus.Psyche;
        if (charunit.currentTile.RemainingRainTurns > 0 && _WeatherManager.RainType == 2) // pride rain
        {
            basestatdamage = (int)charunit.AjustedStats.Resistance + UnitSkillBonus.Resistance;
        }




        if (charunit.telekinesisactivated)
        {
            baseweapondamage = (int)(baseweapondamage * 0.25f);
        }

        int unitbasedamage = baseweapondamage + (int)(basestatdamage * 3f / 4f);
        return unitbasedamage;

    }

    private float CalculateRainDamageBonus(UnitScript unit, UnitScript target = null)
    {
        float damagebonus = 1f;
        Character charunit = unit.UnitCharacteristics;




        if (charunit.enemyStats != null)
        {
            if (charunit.enemyStats.monsterStats != null)
            {
                //If the attacker is pluvial and the weather is rain, increase damage by 10%
                if (charunit.enemyStats.monsterStats.ispluvial && unit.GetWeatherType() == "rain")
                {
                    damagebonus += 0.15f;
                }

                //If the attacker is pluvial and the weather is sun, decrease damage by 10%
                if (charunit.enemyStats.monsterStats.ispluvial && unit.GetWeatherType() == "sun")
                {
                    damagebonus -= 0.15f;
                }
            }
        }
        if (target != null)
        {
            Character chartarget = target.UnitCharacteristics;
            if (chartarget.enemyStats != null)
            {
                if (chartarget.enemyStats.monsterStats != null)
                {
                    //If the defender is pluvial and the weather is rain, decrease damage by 10%
                    if (chartarget.enemyStats.monsterStats.ispluvial && target.GetWeatherType() == "rain")
                    {
                        damagebonus -= 0.15f;
                    }
                    //If the defender is pluvial and the weather is sun, increase damage by 10%
                    if (chartarget.enemyStats.monsterStats.ispluvial && target.GetWeatherType() == "sun")
                    {
                        damagebonus += 0.15f;
                    }
                    //If the defender is a machine and the weather is rain, increase damage by 20%
                    if (chartarget.enemyStats.monsterStats.ismachine && target.GetWeatherType() == "rain")
                    {
                        damagebonus += 0.2f;
                    }
                }
            }
        }

        return damagebonus;
    }

    public (UnitScript, bool) CalculatedoubleAttack(UnitScript unit, UnitScript target, AllStatsSkillBonus UnitSkillBonus, AllStatsSkillBonus TargetSkillBonus)
    {
        Character charunit = unit.UnitCharacteristics;
        Character chartarget = target.UnitCharacteristics;

        BaseStats unitweaponstatbonus;
        BaseStats targetweaponstatbonus;

        (unitweaponstatbonus, targetweaponstatbonus) = GetWeaponStatBonus(unit, target);

        int unitbasespeed = (int)charunit.AjustedStats.Speed + UnitSkillBonus.Speed + (int)unitweaponstatbonus.Speed;



        int targetbasespeed = (int)chartarget.AjustedStats.Speed + TargetSkillBonus.Speed + (int)targetweaponstatbonus.Speed;



        int SpeedDiff = unitbasespeed - targetbasespeed;


        bool IsUnitOnSlothRainTile = false;
        bool IsTargetOnSlothRainTile = false;
        if (_WeatherManager.RainType == 6) // Sloth Rain
        {
            if (charunit.currentTile != null && charunit.currentTile.RemainingRainTurns > 0)
            {
                IsUnitOnSlothRainTile = true;
            }
            if (chartarget.currentTile != null && chartarget.currentTile.RemainingRainTurns > 0)
            {
                IsTargetOnSlothRainTile = true;
            }
        }



        if (unit.GetSkill(39) && !target.GetSkill(39) && !IsUnitOnSlothRainTile) // Thousand Needles
        {
            return (unit, true);
        }
        if (target.GetSkill(39) && !unit.GetSkill(39) && !IsTargetOnSlothRainTile) // Thousand Needles
        {
            return (target, true);
        }

        if (!IsUnitOnSlothRainTile)
        {
            if (SpeedDiff >= 20)
            {
                return (unit, true);
            }
            else if (SpeedDiff >= 7)
            {
                return (unit, false);
            }
        }
        if (!IsTargetOnSlothRainTile)
        {
            if (SpeedDiff <= -20)
            {
                return (target, true);
            }
            else if (SpeedDiff <= -7)
            {
                return (target, false);
            }
        }
        return (null, false);

    }

    public (BaseStats, BaseStats) GetWeaponStatBonus(UnitScript unit, UnitScript target)
    {
        BaseStats unitstatbonus = new BaseStats();
        BaseStats targetstatbonus = new BaseStats();

        equipment unitfirstweapon = unit.GetFirstWeapon();
        equipment targetfirstweapon = null;
        if (target != null)
        {
            targetfirstweapon = target.GetFirstWeapon();
        }

        if (unitfirstweapon.type.ToLower() == "sword")
        {
            int increaseamount = 2;
            if (unitfirstweapon.Modifier != null && unitfirstweapon.Modifier != "" && unitfirstweapon.Modifier.ToLower() == "quick")
            {
                increaseamount = 3;
            }
            unitstatbonus.Speed += unitfirstweapon.Grade * increaseamount;
            unitstatbonus.Dexterity += unitfirstweapon.Grade * increaseamount;
        }
        if (targetfirstweapon != null && targetfirstweapon.type.ToLower() == "sword")
        {
            int increaseamount = 2;
            if (targetfirstweapon.Modifier != null && targetfirstweapon.Modifier != "" && targetfirstweapon.Modifier.ToLower() == "quick")
            {
                increaseamount = 3;
            }
            targetstatbonus.Speed += targetfirstweapon.Grade * increaseamount;
            targetstatbonus.Dexterity += targetfirstweapon.Grade * increaseamount;
        }

        if (unitfirstweapon.type.ToLower() == "greatsword")
        {
            if (unitfirstweapon.Modifier != null && unitfirstweapon.Modifier != "" && unitfirstweapon.Modifier.ToLower() == "heavyweight")
            {
                unitstatbonus.Speed -= unitfirstweapon.Grade * 2;
            }
            else if (unitfirstweapon.Modifier != null && unitfirstweapon.Modifier != "" && unitfirstweapon.Modifier.ToLower() != "lightweight")
            {
                unitstatbonus.Speed -= unitfirstweapon.Grade;
            }

        }
        if (targetfirstweapon != null && targetfirstweapon.type.ToLower() == "greatsword")
        {
            if (targetfirstweapon.Modifier != null && targetfirstweapon.Modifier != "" && targetfirstweapon.Modifier.ToLower() == "heavyweight")
            {
                targetstatbonus.Speed -= targetfirstweapon.Grade * 2;
            }
            else if (targetfirstweapon.Modifier != null && targetfirstweapon.Modifier != "" && targetfirstweapon.Modifier.ToLower() != "lightweight")
            {
                targetstatbonus.Speed -= targetfirstweapon.Grade;
            }
        }

        if (targetfirstweapon != null && targetfirstweapon.type.ToLower() == "spear")
        {
            if (targetfirstweapon.Modifier != null && targetfirstweapon.Modifier != "" && targetfirstweapon.Modifier.ToLower() == "precise")
            {
                unitstatbonus.Dexterity -= targetfirstweapon.Grade * 3;
            }
            else
            {
                unitstatbonus.Dexterity -= targetfirstweapon.Grade * 2;
            }

        }
        if (unitfirstweapon.type.ToLower() == "spear")
        {
            if (unitfirstweapon.Modifier != null && unitfirstweapon.Modifier != "" && unitfirstweapon.Modifier.ToLower() == "precise")
            {
                targetstatbonus.Dexterity -= unitfirstweapon.Grade * 3;
            }
            else
            {
                targetstatbonus.Dexterity -= unitfirstweapon.Grade * 2;
            }

            if (target != null && unitfirstweapon.Modifier != null && unitfirstweapon.Modifier != "" && unitfirstweapon.Modifier.ToLower() == "piercing")
            {
                targetstatbonus.Defense -= (target.UnitCharacteristics.AjustedStats.Defense * 25f) / 100f;
            }
        }

        return (unitstatbonus, targetstatbonus);
    }


    public int CalculateHit(UnitScript unit, UnitScript target, AllStatsSkillBonus UnitSkillBonus, AllStatsSkillBonus TargetSkillBonus)
    {
        int HitRate = CalculateBaseHitUnit(unit, target, UnitSkillBonus);
        int DodgeRate = CalculateBaseDodgeUnit(target, unit, TargetSkillBonus);

        int finalhit = (HitRate - DodgeRate);
        if (finalhit < 0)
        {
            finalhit = 0;
        }
        if (finalhit > 100)
        {
            finalhit = 100;
        }

        return finalhit;

    }
    public int CalculateBaseDodgeUnit(UnitScript unit, UnitScript target, AllStatsSkillBonus UnitSkillBonus)
    {
        Character charunit = unit.UnitCharacteristics;


        GridSquareScript unitTile = charunit.currentTile;

        GridSquareScript targetTile = null;

        if (target != null)
        {
            targetTile = target.UnitCharacteristics.currentTile;
        }

        int UnitLuckMod = unit.GetHitLuckModificator();

        int tileDodogeBonus = GetTileDodgeBonus(unitTile);
        BaseStats unitweaponstatbonus;
        BaseStats targetweaponstatbonus;

        int ElevationDifferenceDodgeBonus = GetTileElevationDifferenceDodgeBonus(unitTile, targetTile);

        (unitweaponstatbonus, targetweaponstatbonus) = GetWeaponStatBonus(unit, target);

        int spdunit = (int)charunit.AjustedStats.Speed + UnitSkillBonus.Speed + (int)unitweaponstatbonus.Speed;

        return (int)(spdunit * 0.4f) + tileDodogeBonus + UnitSkillBonus.Dodge + UnitLuckMod + ElevationDifferenceDodgeBonus;
    }

    public int CalculateBaseHitUnit(UnitScript unit, UnitScript target, AllStatsSkillBonus UnitSkillBonus)
    {
        Character charunit = unit.UnitCharacteristics;


        GridSquareScript unitTile = charunit.currentTile;



        int UnitLuckMod = unit.GetHitLuckModificator();




        int hitrateweapon = unit.GetFirstWeapon().BaseHit;
        int tileHitbonus = GetTileHitBonus(unitTile);
        BaseStats unitweaponstatbonus;
        BaseStats targetweaponstatbonus;



        (unitweaponstatbonus, targetweaponstatbonus) = GetWeaponStatBonus(unit, target);

        int dexunit = (int)charunit.AjustedStats.Dexterity + UnitSkillBonus.Dexterity + (int)unitweaponstatbonus.Dexterity;

        return (int)(hitrateweapon + dexunit * 0.3f) + tileHitbonus + UnitSkillBonus.Hit + UnitLuckMod;
    }



    private int GetTileDodgeBonus(GridSquareScript unitTile)
    {

        if (unitTile == null)
        {
            return 0;
        }

        int tilebonus = 0;

        string unittype = unitTile.type;


        if (unittype.ToLower() == "forest")
        {
            tilebonus += 20;
        }
        else if (unittype.ToLower() == "ruins")
        {
            tilebonus += 10;
        }
        else if (unittype.ToLower() == "water")
        {
            tilebonus -= 20;
        }
        else if (unittype.ToLower() == "fortification")
        {
            tilebonus += 5;
        }
        else if (unittype.ToLower() == "fog")
        {
            tilebonus += 20;
        }

        return tilebonus;
    }

    private int GetTileHitBonus(GridSquareScript unitTile)
    {

        if (unitTile == null)
        {
            return 0;
        }

        int tilebonus = 0;

        string unittype = unitTile.type;

        if (unittype.ToLower() == "ruins")
        {
            tilebonus += 10;
        }
        else if (unittype.ToLower() == "fortification")
        {
            tilebonus += 15;
        }
        else if (unittype.ToLower() == "fog")
        {
            tilebonus += 20;
        }


        return tilebonus;
    }

    private int GetTileElevationDifferenceDodgeBonus(GridSquareScript unitTile, GridSquareScript targetTile)
    {

        if (unitTile == null || targetTile == null)
        {
            return 0;
        }

        int tilebonus = 0;

        if (!targetTile.isstairs && !unitTile.isstairs)
        {
            if (targetTile.elevation != unitTile.elevation)
            {
                tilebonus += 40 * (unitTile.elevation - targetTile.elevation);
            }
        }

        return tilebonus;
    }



    public int CalculateCrit(UnitScript unit, UnitScript target, AllStatsSkillBonus UnitSkillBonus, AllStatsSkillBonus TargetSkillBonus)
    {
        Character charunit = unit.UnitCharacteristics;
        Character chartarget = null;



        int critweapon = unit.GetFirstWeapon().BaseCrit;

        BaseStats unitweaponstatbonus;
        BaseStats targetweaponstatbonus;

        (unitweaponstatbonus, targetweaponstatbonus) = GetWeaponStatBonus(unit, target);

        int dexunit = (int)charunit.AjustedStats.Dexterity + UnitSkillBonus.Dexterity + (int)unitweaponstatbonus.Dexterity;

        int spdtarget = 0;



        int UnitLuckMod = unit.GetCritLuckModificator();

        int TargetLuckMod = 0;


        if (target != null)
        {
            chartarget = target.UnitCharacteristics;
            spdtarget = (int)chartarget.AjustedStats.Speed + TargetSkillBonus.Speed + (int)targetweaponstatbonus.Speed;
            TargetLuckMod = target.GetCritLuckModificator();
        }
        else
        {
            TargetSkillBonus = new AllStatsSkillBonus();
        }

        int finalcritrate = (int)(critweapon + dexunit / 2f - spdtarget / 7f + UnitSkillBonus.Crit + UnitLuckMod - TargetLuckMod - TargetSkillBonus.CritAvoid);

        if (finalcritrate < 0)
        {
            finalcritrate = 0;
        }
        if (finalcritrate > 100)
        {
            finalcritrate = 100;
        }

        return finalcritrate;
    }



    public void BladeMenuButton()
    {
        if (TutorialScript.instance != null && TutorialScript.instance.enabled)
        {
            return;
        }
        ItemsScript.gameObject.SetActive(true);
        FindAnyObjectByType<EventSystem>().SetSelectedGameObject(ItemsScript.transform.GetChild(0).gameObject);
    }

    public void WaitButton()
    {
        if (TutorialScript.instance != null && TutorialScript.instance.enabled && !TutorialScript.instance.secondenemyattacked)
        {
            return;
        }
        gameObject.SetActive(false);
        ActionManager.instance.WaitButton();
    }

    public void CancelButton()
    {
        if (TutorialScript.instance != null && TutorialScript.instance.enabled)
        {
            return;
        }
        gameObject.SetActive(false);
        ActionManager.instance.ResetAction();
    }

    public void CommandButtonFunction()
    {
        if (target != null)
        {
            List<Skill> Commands = target.GetComponent<UnitScript>().GetCommands();
            if (Commands.Count > 0)
            {
                CommandGO.SetActive(true);
                CommandGO.GetComponent<CommandScript>().target = target;
                CommandGO.GetComponent<CommandScript>().CommandList = Commands;
                CommandGO.GetComponent<CommandScript>().InitializeButtons();
                FindAnyObjectByType<EventSystem>().SetSelectedGameObject(CommandGO.transform.GetChild(0).gameObject);
            }
        }
    }

    public void SpecialButtonFunction()
    {
        if (target != null)
        {
            List<GameObject> SpecialInteractors = target.GetComponent<UnitScript>().GetSpectialInteraction();
            if (SpecialInteractors.Count > 0)
            {
                SpecialCommandGO.SetActive(true);
                SpecialCommandGO.GetComponent<SpecialCommandsScript>().target = target;
                SpecialCommandGO.GetComponent<SpecialCommandsScript>().SpecialInteractos = SpecialInteractors;
                SpecialCommandGO.GetComponent<SpecialCommandsScript>().InitializeButtons();
                FindAnyObjectByType<EventSystem>().SetSelectedGameObject(SpecialCommandGO.transform.GetChild(0).gameObject);
            }
        }
    }

    private bool allowtelekinesisChangeFromTutorial()
    {
        if (TutorialScript.instance != null && TutorialScript.instance.enabled && !TutorialScript.instance.firstenemyattacked)
        {
            return false;
        }
        return true;
    }

}

