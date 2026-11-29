using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

//This script is similar to the terminal interact script, basically it handles camera switching, UI activation and
//disables player movement
public class ComputerInteract : MonoBehaviour
{
    public Camera pcPOV;
    public GameObject mouseCanvas;
    public GameObject scannerScreen;
    public GameObject player;

    private bool usingComputer = false;

    public ControlsManager controlsManager;

    public bool IsUsingComputer
    {
        get { return usingComputer; }
    }

    private CharacterController playerController;

    void Start()
    {
        playerController = player.GetComponent<CharacterController>();

        pcPOV.gameObject.SetActive(false);
        mouseCanvas.SetActive(false);
        scannerScreen.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Exit computer
        if (usingComputer && (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape) || Gamepad.current != null &&
             Gamepad.current.buttonNorth.wasPressedThisFrame))
        {
            usingComputer = false;
            controlsManager.SetInteraction(ControlsManager.InteractionType.Normal);

            EventSystem.current?.SetSelectedGameObject(null);

            FindAnyObjectByType<PlayerInteraction>().EndInteraction();

            pcPOV.gameObject.SetActive(false);
            mouseCanvas.SetActive(false);
            scannerScreen.SetActive(false);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            MouseLook.CanMove = true;

            playerController.enabled = true;
        }
    }

    public void Interact()
    {
        if (usingComputer)
        {
            return;
        }

        usingComputer = true;
        controlsManager.SetInteraction(ControlsManager.InteractionType.Computer);

        pcPOV.gameObject.SetActive(true);
        mouseCanvas.SetActive(true);
        scannerScreen.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        MouseLook.CanMove = false;

        playerController.enabled = false;
    }

    public void ForceCloseComputer()
    {
        if (usingComputer)
        {
            usingComputer = false;
            controlsManager.SetInteraction(ControlsManager.InteractionType.Normal);

            EventSystem.current?.SetSelectedGameObject(null);

            FindAnyObjectByType<PlayerInteraction>().EndInteraction();

            pcPOV.gameObject.SetActive(false);
            mouseCanvas.SetActive(false);
            scannerScreen.SetActive(false);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            MouseLook.CanMove = true;

            playerController.enabled = true;
        }
    }
}