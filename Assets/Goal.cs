using UnityEngine;

public class Goal : MonoBehaviour
{
    private Renderer rend;

    private void Start()
    {
        rend = GetComponent<Renderer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (rend != null)
            {
                rend.material.color = Color.green;
            }

            Debug.Log("Goal reached!");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.WinGame();
            }
        }
    }
}