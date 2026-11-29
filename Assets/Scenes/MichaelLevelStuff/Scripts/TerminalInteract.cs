using UnityEngine;
using UnityEngine.InputSystem;

//This script handles the initial interaction of the terminal which locks player movement, switches cameras,
//enables terminal input and can reverse it all back to normal
public class TerminalInteract : MonoBehaviour
{
    public Camera playerCamera;
    public Camera TerminalCamera;

    public MonoBehaviour playerMovement;
    public GameObject begonUnityButtons;
    public GameObject terminalCanvas;

    public TerminalInterface terminalInterface;

    //Check this only for terminals that require power
    public bool requiresPower = false;

    private bool usingTerminal = false;
    private bool hasPower = true;

    public ControlsManager controlsManager;

    void Start()
    {
        TerminalCamera.enabled = false;

        //Terminals that require power start without it
        hasPower = !requiresPower;

        if (terminalCanvas != null)
        {
            terminalCanvas.SetActive(hasPower);
        }

        begonUnityButtons.SetActive(false);

        terminalInterface.SetInputEnabled(false);
    }

    void Update()
    {
        if (usingTerminal &&
            (Input.GetMouseButtonDown(1) || Gamepad.current != null &&
             Gamepad.current.buttonNorth.wasPressedThisFrame))
        {
            CloseTerminal();
        }
    }

    public void Interact()
    {
        if (usingTerminal)
        {
            return;
        }

        OpenTerminal();
    }

    void OpenTerminal()
    {
        usingTerminal = true;
        controlsManager.SetInteraction(ControlsManager.InteractionType.Terminal);

        playerCamera.enabled = false;
        TerminalCamera.enabled = true;

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        //Only show the computer UI if the terminal has power
        begonUnityButtons.SetActive(hasPower);

        if (terminalCanvas != null)
        {
            terminalCanvas.SetActive(hasPower);
        }

        terminalInterface.SetInputEnabled(hasPower);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        MouseLook.CanMove = false;
    }

    //Called by the fuse box when power is restored
    public void RestorePower()
    {
        hasPower = true;

        //If the player is already using this terminal, enable its UI immediately
        if (usingTerminal)
        {
            begonUnityButtons.SetActive(true);
            terminalInterface.SetInputEnabled(true);

            if (terminalCanvas != null)
            {
                terminalCanvas.SetActive(true);
            }
        }
    }

    void CloseTerminal()
    {
        usingTerminal = false;
        controlsManager.SetInteraction(ControlsManager.InteractionType.Normal);

        terminalInterface.SetInputEnabled(false);

        FindAnyObjectByType<PlayerInteraction>().EndInteraction();

        TerminalCamera.enabled = false;
        playerCamera.enabled = true;

        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        begonUnityButtons.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        MouseLook.CanMove = true;
    }

    // Reference for when Jit gets yo ass
    public void ForceCloseTerminal()
    {
        if (usingTerminal)
        {
            CloseTerminal();
        }
    }
}
