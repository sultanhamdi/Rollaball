using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Modification: press R at any time to reload the level.
// Lives on its own object because the Player is destroyed on defeat.
public class GameRestart : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
