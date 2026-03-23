using UnityEngine;

public class BallRespawn : MonoBehaviour
{
    public Transform spawnPoint;
    private Rigidbody rb;

    public float fallLimit = -5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Respawn();
    }

    void Update()
    {
        if (transform.position.y < fallLimit)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        transform.position = spawnPoint.position;
        transform.rotation = Quaternion.identity;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetPlatform();
        }
    }

    public void KillBall()
    {
        Debug.Log("Ball manually respawned");
        Respawn();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Trap"))
        {
            Respawn();
        }
        else if (other.CompareTag("Goal"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.WinGame();
            }
        }
        else if (other.CompareTag("Checkpoint"))
        {
            Checkpoint cp = other.GetComponent<Checkpoint>();
            if (cp != null && cp.respawnPoint != null)
            {
                spawnPoint = cp.respawnPoint;
            }
        }
    }
}