using UnityEngine;

//This one handles picking up the new fuse
public class FusePickup : MonoBehaviour
{
    public GameObject offHandFuse;

    private bool collected = false;
    private bool hasFuse = false;

    public bool HasFuse
    {
        get { return hasFuse; }
    }

    void Start()
    {
        //Hide the offhand fuse until it is nabbed
        offHandFuse.SetActive(false);
    }

    //Called by PlayerInteraction
    public void Interact()
    {
        if (collected)
            return;

        collected = true;
        hasFuse = true;

        //Show the fuse in the player's HUD
        offHandFuse.SetActive(true);

        //Remove the physical fuse from the world
        gameObject.SetActive(false);
    }

    //Called when the player installs the fuse
    public void ConsumeFuse()
    {
        if (!hasFuse)
            return;

        hasFuse = false;

        //Remove the fuse from the player's hand
        offHandFuse.SetActive(false);
    }
}
