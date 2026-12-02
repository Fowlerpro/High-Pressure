using UnityEngine;

//Ths script is supposed to help with our projects optimziation
//It destroys a list of objects when the player enters a specific trigger box
public class WorldDestroy : MonoBehaviour
{
    public GameObject[] objectsToDestroy;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            foreach (GameObject obj in objectsToDestroy)
            {
                if (obj != null)
                {
                    Destroy(obj);
                }
            }
        }
    }
}
