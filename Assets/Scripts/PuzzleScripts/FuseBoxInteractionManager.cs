using UnityEngine;

//This script handles the whole interaction of the outdoor fusebox
public class FuseBoxInteractionManager : MonoBehaviour
{
    public Animator doorAnimator;
    public GameObject fuseSparks;

    public FuseBoxInteract fuseBoxInteract;
    public Collider fuseBoxInteractCollider;

    public bool leftClampOpened = false;
    public bool rightClampOpened = false;
    public bool bottomLeverOpened = false;

    public void Start()
    {
        fuseBoxInteract.enabled = false;
        fuseBoxInteractCollider.enabled = false;
    }

    public bool BothClampsOpened
    {
        get
        {
            return leftClampOpened && rightClampOpened;
        }
    }

    public bool AllStepsComplete
    {
        get
        {
            return BothClampsOpened && bottomLeverOpened;
        }
    }

    public void CompleteStep(int stepNumber)
    {
        if (stepNumber == 1)
        {
            leftClampOpened = true;
        }
        else if (stepNumber == 2)
        {
            rightClampOpened = true;
        }
        else if (stepNumber == 3)
        {
            if (!BothClampsOpened)
            {
                return;
            }

            bottomLeverOpened = true;
        }

        if (AllStepsComplete)
        {
            doorAnimator.SetTrigger("openDoor");

            //Enable sparks when the fuse box opens
            fuseSparks.SetActive(true);

            fuseBoxInteract.enabled = true;
            fuseBoxInteractCollider.enabled = true;
        }
    }
}
