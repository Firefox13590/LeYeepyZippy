using UnityEngine;
using UnityEngine.InputSystem;

public class Lobby : MonoBehaviour
{
    public Canvas canvas;

    private void OnEnable()
    {
        PlayerInputManager.instance.onPlayerJoined += OnPlayerJoined;
    }
    private void OnDisable()
    {
        PlayerInputManager.instance.onPlayerJoined -= OnPlayerJoined;
    }



    void OnPlayerJoined(PlayerInput playerInput)
    {
        if (playerInput.currentControlScheme == "Keyboard&Mouse")
        {
            canvas.worldCamera = playerInput.camera;
        }
    }

}
