using UnityEngine;

public class OutofLevelKillzone : MonoBehaviour
{
    // Detects when the player enters the killzone.
    private void OnTriggerEnter(Collider other)
    {
        // Only affect objects tagged as Player.
        if (other.CompareTag("Player"))
        {
            // Get the player's respawn script.
            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();

            // If the player has a respawn script, call Respawn.
            if (respawn != null)
            {
                respawn.Respawn();
            }
        }
    }
}

