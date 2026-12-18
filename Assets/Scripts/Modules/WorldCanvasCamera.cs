using UnityEngine;
using UnityEngine.InputSystem;

public class WorldCanvasCamera : MonoBehaviour
{
    public Canvas canvas;

    private void Awake()
    {
        if (CompareTag("Untagged")) tag = "MinigameBehaviour";
    }
    private void Start()
    {
        Reassign();
    }
    private void OnEnable()
    {
        PlayerInputManager.instance.onPlayerJoined += OnPlayerJoined;
        //PreviewCamera.OnPreviewCameraEnded += Reassign;
    }
    private void OnDisable()
    {
        PlayerInputManager.instance.onPlayerJoined -= OnPlayerJoined;
        //PreviewCamera.OnPreviewCameraEnded -= Reassign;
    }
    void Reassign()
    {
        Debug.Log("Reassign");
        for (int i = 0; i < GameManager.Instance.Players.Count; i++)
        {
            OnPlayerJoined(GameManager.Instance.Players[i].GetComponent<PlayerInput>());
        }
    }



    void OnPlayerJoined(PlayerInput playerInput)
    {
        Debug.Log($"Canvas: " + canvas);
        if (playerInput.currentControlScheme == "Keyboard&Mouse")
        {
            Debug.Log("PC player");
            Debug.Log(canvas.worldCamera, canvas.worldCamera);
            if (canvas.worldCamera == null) canvas.worldCamera = playerInput.camera;
            Debug.Log(canvas.worldCamera, canvas.worldCamera);
        }
    }
}
