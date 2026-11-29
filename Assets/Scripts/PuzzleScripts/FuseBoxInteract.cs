using UnityEngine;
using UnityEngine.InputSystem;

//This script handles the fuse box camera interaction and its internal controls
public class FuseBoxInteract : MonoBehaviour
{
    public Camera playerCamera;
    public Camera FuseBoxCamera;

    public MonoBehaviour playerMovement;

    public GameObject fuseBoxCanvas;

    public TerminalInteract thirdTerminal;

    // Fuse references
    public FusePickup fusePickup;
    public GameObject installedFuse;

    // Sparking effect while the fuse is missing
    public GameObject fuseSparks;

    // Indoor lever
    public Animator indoorLeverAnimator;

    private bool leverActivated = false;

    private bool usingFuseBox = false;
    private bool fuseInstalled = false;

    // Power restoration
    public GameObject electricityVFX;

    private int openedFrame;

    public ControlsManager controlsManager;

    void Start()
    {
        FuseBoxCamera.enabled = false;

        //Hide the internal fuse until it is installed
        installedFuse.SetActive(false);
        fuseSparks.SetActive(false);
        fuseBoxCanvas.SetActive(false);
    }

    void Update()
    {
        if (usingFuseBox)
        {
            //Exit the fuse box
            if (Input.GetMouseButtonDown(1) ||
                (Gamepad.current != null &&
                Gamepad.current.buttonNorth.wasPressedThisFrame))
            {
                CloseFuseBox();
                return;
            }

            //Prevent the button used to enter from also placing the fuse
            if (Time.frameCount > openedFrame && Gamepad.current != null)
            {
                //West button = Place fuse
                if (Gamepad.current.buttonWest.wasPressedThisFrame)
                {
                    PlaceFuse();
                }

                //South button = Activate lever
                if (Gamepad.current.buttonSouth.wasPressedThisFrame)
                {
                    ActivateLever();
                }
            }
        }
    }

    public void Interact()
    {
        if (usingFuseBox)
        {
            return;
        }

        OpenFuseBox();
    }

    void OpenFuseBox()
    {
        usingFuseBox = true;
        controlsManager.SetInteraction(ControlsManager.InteractionType.Fusebox);
        openedFrame = Time.frameCount;

        playerCamera.enabled = false;
        FuseBoxCamera.enabled = true;

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        fuseBoxCanvas.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        MouseLook.CanMove = false;
    }

    void CloseFuseBox()
    {
        usingFuseBox = false;
        controlsManager.SetInteraction(ControlsManager.InteractionType.Normal);

        FindAnyObjectByType<PlayerInteraction>().EndInteraction();

        FuseBoxCamera.enabled = false;
        playerCamera.enabled = true;

        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        fuseBoxCanvas.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        MouseLook.CanMove = true;
    }

    //Called by the Place Fuse Unity Button or controller
    public void PlaceFuse()
    {
        if (!usingFuseBox || fuseInstalled || !fusePickup.HasFuse)
        {
            return;
        }

        //Remove the fuse from the player's hand
        fusePickup.ConsumeFuse();

        //Show the fuse inside the fuse box
        installedFuse.SetActive(true);
        fuseSparks.SetActive(false);

        fuseInstalled = true;
    }

    //Called by the Lever Unity Button or controller
    public void ActivateLever()
    {
        if (!usingFuseBox || leverActivated)
        {
            return;
        }

        //Play the jammed animation if no fuse is installed
        if (!fuseInstalled)
        {
            indoorLeverAnimator.SetTrigger("Jammed");
            return;
        }

        //Play the activation animation if the fuse is installed
        indoorLeverAnimator.SetTrigger("Activate");
        leverActivated = true;
    }

    //Called when the indoor lever activation animation finishes
    public void RestorePower()
    {
        //Activate the electricity effect
        electricityVFX.SetActive(true);

        //Restore power to the third terminal
        thirdTerminal.RestorePower();
    }

    // Reference for when Jit gets yo ass
    public void ForceCloseFuseBox()
    {
        if (usingFuseBox)
        {
            CloseFuseBox();
        }
    }
}
