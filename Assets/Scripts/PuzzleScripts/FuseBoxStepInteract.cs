using UnityEngine;

//This tells the other scripts that this specific object is interactable on the fusebox
public class FuseBoxStepInteract : MonoBehaviour
{
    public FuseBoxInteractionManager fuseBoxManager;

    public Animator clampAnimator;
    public Animator leverAnimator;

    // 1 = Left Clamp
    // 2 = Right Clamp
    // 3 = Bottom Lever
    public int stepNumber;

    private bool hasInteracted = false;

    public void Interact()
    {
        if (hasInteracted)
        {
            return;
        }

        // Prevent the lever from being activated before both clamps
        if (stepNumber == 3 && !fuseBoxManager.BothClampsOpened)
        {
            return;
        }

        hasInteracted = true;

        // Play the correct clamp animation
        if (stepNumber == 1)
        {
            clampAnimator.SetTrigger("openLeft");
        }
        else if (stepNumber == 2)
        {
            clampAnimator.SetTrigger("openRight");
        }
        else if (stepNumber == 3)
        {
            leverAnimator.SetTrigger("openLever");
        }

        fuseBoxManager.CompleteStep(stepNumber);

        GetComponent<Collider>().enabled = false;
    }
}
