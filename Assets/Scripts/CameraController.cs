using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;

    void Start()
    {
        offset = transform.position - player.transform.position;
    }

    void LateUpdate()
    {
        // The player is destroyed when it loses.
        if (player != null)
        {
            transform.position = player.transform.position + offset;
        }
    }
}
