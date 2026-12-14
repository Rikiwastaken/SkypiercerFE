using TMPro;
using Unity.Collections.LowLevel.Unsafe;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class OptionDifficultyButton : MonoBehaviour
{

    public Button IncreaseButton;
    public Button LowerButton;
    [SerializeField] private Image Bar;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private string BaseText;
    [SerializeField] private string Extension;
    [SerializeField] private float DefaultValue=100;
    public float VariationWhenSelected = 10;
    public float MinValue;
    public float MaxValue;

    public void SetUp(float minvalue, float maxvalue)
    {
        MinValue = minvalue;
        MaxValue = maxvalue;
    }


    public void UpdateBox(float newvalue)
    {



        text.text = BaseText + newvalue + Extension;
        Bar.fillAmount = (newvalue-MinValue) / (MaxValue - MinValue);
    }

#if UNITY_EDITOR
    [ContextMenu("initialize button in Editor")]
    private void InitializeButton()
    {
        IncreaseButton.name = name + "More";
        LowerButton.name = name + "Less";
        text.text = BaseText + DefaultValue + Extension;
        EditorUtility.SetDirty(gameObject);
    }
#endif
}
