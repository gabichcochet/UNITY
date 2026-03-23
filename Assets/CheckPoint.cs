using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Transform respawnPoint;
    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        if (other.CompareTag("Player"))
        {
            activated = true;
            Debug.Log("Checkpoint reached");
        }
    }
}