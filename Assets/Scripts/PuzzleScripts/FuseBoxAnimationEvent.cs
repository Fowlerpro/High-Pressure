using UnityEngine;

public class FuseBoxAnimationEvent : MonoBehaviour
{
    public FuseBoxInteract fuseBoxInteract;

    //Called by the indoor lever activation animation
    public void RestorePower()
    {
        fuseBoxInteract.RestorePower();
    }
}
