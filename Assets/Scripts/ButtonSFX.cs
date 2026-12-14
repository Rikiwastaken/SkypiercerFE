using UnityEngine;
using FMODUnity;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSFX : MonoBehaviour
{
    [SerializeField] private StudioEventEmitter ButtonChangeEvent;
    [SerializeField] private StudioEventEmitter ButtonactivatedEvent;

    private GameObject previousbutton;
    private GameObject currentbutton;
    private Button currentButtonComponent;

    void Update()
    {
        if (EventSystem.current != null)
        {
            currentbutton = EventSystem.current.currentSelectedGameObject;

            if (currentbutton != null)
            {
                if (currentbutton != previousbutton)
                {
                    ButtonChangeEvent.Play();

                    if (currentButtonComponent != null)
                    {
                        currentButtonComponent.onClick.RemoveListener(PlayActivatedEvent);
                    }

                    currentButtonComponent = currentbutton.GetComponent<Button>();

                    if (currentButtonComponent != null)
                    {
                        currentButtonComponent.onClick.AddListener(PlayActivatedEvent);
                    }
                }
            }
            else
            {
                if (currentButtonComponent != null)
                {
                    currentButtonComponent.onClick.RemoveListener(PlayActivatedEvent);
                    currentButtonComponent = null;
                }
            }
        }

        previousbutton = currentbutton;
    }

    private void PlayActivatedEvent()
    {
        ButtonactivatedEvent.Play();
    }
}