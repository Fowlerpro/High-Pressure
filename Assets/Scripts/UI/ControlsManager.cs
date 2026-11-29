using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

//This script manages the controls accessibility panel
//It changes the displayed controls depending on what the player is interacting with
public class ControlsManager : MonoBehaviour
{
    public GameObject controlsPanel;
    public TMP_Text headerText;
    public TMP_Text controlsText;

    public GameObject tabPrompt;

    public Animator controlsAnimator;

    public enum InteractionType
    {
        Normal,
        Fusebox,
        DialPad,
        Terminal,
        Computer,
        Door
    }

    public InteractionType currentInteraction = InteractionType.Normal;

    private bool controlsOpen = false;

    void Start()
    {
        UpdateControlsText();
    }

    void Update()
    {
        //Keyboard Tab input
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ToggleControls();
        }

        //Controller R3 input
        if (Gamepad.current != null && Gamepad.current.rightStickButton.wasPressedThisFrame)
        {
            ToggleControls();
        }
    }

    //Opens or closes the controls panel
    public void ToggleControls()
    {
        controlsOpen = !controlsOpen;

        if (controlsOpen)
        {
            controlsAnimator.SetTrigger("Open");
            tabPrompt.SetActive(false);
        }
        else
        {
            controlsAnimator.SetTrigger("Close");
            tabPrompt.SetActive(true);
        }
    }

    //Changes the current interaction and updates the controls text
    public void SetInteraction(InteractionType newInteraction)
    {
        currentInteraction = newInteraction;
        UpdateControlsText();
    }

    //Updates the text displayed in the controls panel
    void UpdateControlsText()
    {
        switch (currentInteraction)
        {
            case InteractionType.Normal:
                headerText.text = "PLAYER CONTROLS";
                controlsText.text =
                    "KEYBOARD & MOUSE\n\n" +
                    "WASD - Move\n" +
                    "Mouse - Look\n" +
                    "Left Click - Interact\n" +
                    "Q / E - Tilt\n" +
                    "SHIFT - Run\n" +
                    "CTRL - Crouch\n\n" +

                    "CONTROLLER\n\n" +
                    "Left Joystick - Move\n" +
                    "Right Joystick - Look\n" +
                    "SQUARE - Interact\n" +
                    "L3 - Run\n" +
                    "LT / RT - Tilt\n" +
                    "X - Crouch";
                break;

            case InteractionType.Fusebox:
                headerText.text = "FUSEBOX CONTROLS";
                controlsText.text =
                    "KEYBOARD & MOUSE\n\n" +
                    "Mouse - Move\n" +
                    "Left Click - Interact\n" +
                    "Right Click - Leave\n\n" +

                    "CONTROLLER\n\n" +
                    "Square - Insert Fuse\n" +
                    "X - Pull Lever\n" +
                    "Triangle - Leave";
                break;

            case InteractionType.DialPad:
                headerText.text = "DIAL PAD CONTROLS";
                controlsText.text =
                    "MOUSE\n\n" +
                    "Mouse - Move\n" +
                    "Left Click - Select\n" +
                    "Right Click - Leave\n\n\n" +

                    "KEYBOARD\n\n" +
                    "WASD / Arrow Keys - Move\n" +
                    "Enter - Select\n" +
                    "Backspace - Clear\n" +
                    "Numpad - Enter Numbers\n\n\n" +

                    "CONTROLLER\n\n" +
                    "Triangle - Leave\n" +
                    "X - Select\n" +
                    "Circle - Clear\n" +
                    "Left Joystick / D-Pad - Move";
                break;

            case InteractionType.Terminal:
                headerText.text = "TERMINAL CONTROLS";
                controlsText.text =
                    "MOUSE\n\n" +
                    "Mouse - Move\n" +
                    "Left Click - Select\n" +
                    "Right Click - Leave\n\n\n" +

                    "KEYBOARD\n\n" +
                    "WASD / Arrow Keys - Select\n" +
                    "Enter - Submit\n" +
                    "Backspace - Clear\n\n\n" +

                    "CONTROLLER\n\n" +
                    "D-Pad - Select\n" +
                    "X - Submit\n" +
                    "Circle - Clear\n" +
                    "Triangle - Leave";
                break;

            case InteractionType.Computer:
                headerText.text = "COMPUTER CONTROLS";
                controlsText.text =
                    "MOUSE\n\n" +
                    "Left Click - Select\n" +
                    "Right Click - Leave\n\n\n" +

                    "KEYBOARD\n\n" +
                    "WASD / Arrow Keys - Move\n" +
                    "Enter - Select\n" +
                    "E - Scan\n\n\n" +

                    "CONTROLLER\n\n" +
                    "D-Pad - Move\n" +
                    "X - Select\n" +
                    "RB - Scan";
                break;
        }
    }
}