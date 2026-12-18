using Data;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.Rendering.Universal;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static Action OnMinigameStart, OnMinigameEnd;

    public GameObject playerPrefab;
    public List<GameObject> Players { get; private set; }
    public GameObject Host { get; private set; }
    public List<GameObject> Participants { get; private set; }
    public List<Camera> Cameras { get; private set; }
    public List<GameObject> MinigameBehaviours { get; private set; }

    [ReadOnly] public SceneType sceneType;
    [HideInInspector] public Camera cameraOverlay;

    bool
        minigameStarted = false,
        allowDebugKeys = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        //InputSystem.actions.FindAction("UI").Disable();
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneChange;
        InputSystem.onDeviceChange += OnDeviceChange;
        PlayerInputManager.instance.onPlayerJoined += OnPlayerJoined;
        PlayerInputManager.instance.onPlayerLeft += OnPlayerLeft;
        PreviewCamera.OnPreviewCameraEnded += MinigameStart;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneChange;
        InputSystem.onDeviceChange -= OnDeviceChange;
        PlayerInputManager.instance.onPlayerJoined -= OnPlayerJoined;
        PlayerInputManager.instance.onPlayerLeft -= OnPlayerLeft;
        PreviewCamera.OnPreviewCameraEnded -= MinigameStart;
    }
    //private void Start()
    //{
    //    Debug.Log("devices: ");
    //    foreach (var item in InputSystem.devices)
    //    {
    //        Debug.Log(item);
    //        Debug.Log(item.name);
    //        Debug.Log(item.displayName);
    //        Debug.Log(item.shortDisplayName);
    //    }
    //}
    private void Update()
    {
        if (allowDebugKeys && Keyboard.current != null && Keyboard.current.ctrlKey.isPressed)
        {
            bool isNumeric = allowDebugKeys = false;
            int numericValue = -1;

            InputSystem.onAnyButtonPress.CallOnce((key) =>
            {
                //Debug.Log($"{key} was pressed");
                //Debug.Log(key.name);
                //Debug.Log(key.displayName);
                //Debug.Log(key.name.Any(char.IsDigit));
                key.name.Any((c) =>
                {
                    if (char.IsDigit(c))
                    {
                        isNumeric = true;
                        numericValue = (int)char.GetNumericValue(c);
                        //Debug.Log(isNumeric);
                        //Debug.Log(numericValue);
                        //Debug.Log(Enum.IsDefined(typeof(SceneType), numericValue));

                        if (numericValue >= 0 && Enum.IsDefined(typeof(SceneType), numericValue))
                        {
                            ChangeScene(numericValue);
                        }
                        return true;
                    }
                    return false;
                });
            });
        }
        if (allowDebugKeys && Keyboard.current != null && Keyboard.current.ctrlKey.wasReleasedThisFrame) allowDebugKeys = true;
    }



    private void Init()
    {
        PlayerInputManager.instance.DisableJoining();

        Cursor.lockState = CursorLockMode.Locked;
        minigameStarted = false;
        allowDebugKeys = false;

        Players = GameObject.FindGameObjectsWithTag("Player").ToList();
        Cameras = FindObjectsByType<Camera>().ToList();
        //cameraCanvas = Cameras.Find((cam) => cam.name == "CameraCanvas");
        cameraOverlay = Cameras.Find((cam) => cam.GetUniversalAdditionalCameraData().renderType == CameraRenderType.Overlay);
        MinigameBehaviours = GameObject.FindGameObjectsWithTag("MinigameBehaviour").ToList();
        foreach (var item in Players)
        {
            //Debug.Log(item, item);
            item.GetComponent<PlayerInput>().camera.GetUniversalAdditionalCameraData().cameraStack.Add(cameraOverlay);
        }
        //Debug.Log(PlayerCount);
        //foreach (var item in Cameras) Debug.Log(item, item);
        //Debug.Log(cameraCanvas);
        foreach (var item in MinigameBehaviours)
        {
            //Debug.Log(item, item);
            item.SetActive(false);
        }

        DefaultPlacePlayers();
        Invoke(nameof(AllowKeyInputs), 1f);
        //if (!new SceneType[] { SceneType.Lobby }.Contains(sceneType))
        //    MinigameStart();
    }

    void OnSceneChange(Scene scene, LoadSceneMode _ = 0)
    {
        Debug.Log($"Chargement scène: " + scene.name);
        sceneType = Enum.TryParse(scene.name, true, out SceneType result) ? result : SceneType.None;
        if (sceneType == SceneType.None)
        {
            Debug.LogError("Le nom de la sc�ne n'est pas reconnue. Assurez-vous que le nom match les valeurs du Enum SceneType sauf SceneType.None");
            return;
        }

        Init();
    }
    void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        switch (change)
        {
            case InputDeviceChange.Added:
            case InputDeviceChange.Reconnected:
                Debug.Log($"Device connected: {device}");
                Debug.Log(device.name);
                Debug.Log(device.displayName);
                Debug.Log(device.shortDisplayName);
                Debug.Log(device.layout);
                //Debug.Log(device.deviceId);

                //if (device.displayName == "OpenXR HMD" && Participants.Count == 0)
                if (device.displayName == "OpenXR HMD")
                {
                    //PlayerInputManager.instance.JoinPlayer(controlScheme: "XR");
                    PlayerInputManager.instance.JoinPlayer(pairWithDevice: device);
                }
                break;
            case InputDeviceChange.Disconnected:
                Debug.Log($"Device disconnected: {device}");
                break;
        }
    }
    void OnPlayerJoined(PlayerInput playerInput)
    {
        if (!Players.Exists((player) => player == playerInput.gameObject))
            Players.Add(playerInput.gameObject);
        DefaultPlacePlayers(new GameObject[] { playerInput.gameObject });
        //if (cameraCanvas != null) playerInput.camera.GetUniversalAdditionalCameraData().cameraStack.Add(cameraCanvas);

        Debug.Log($"{playerInput} has joined");
        //Debug.Log(PlayerInput.all.Count);
        Debug.Log(playerInput.name);
        //Debug.Log(playerInput.playerIndex);
        Debug.Log(playerInput.currentControlScheme);
        //Debug.Log(playerInput.actions);
        //foreach (var item in playerInput.actions)
        //{
        //    Debug.Log(item);
        //}
        //Debug.Log(playerInput.actionEvents);
        //for (int i = 0; i < playerInput.actionEvents.Count; i++)
        //{
        //    Debug.Log(playerInput.actionEvents[i]);
        //}
        //Debug.Log(playerInput.currentActionMap);
        //foreach (var item in playerInput.currentActionMap)
        //{
        //    Debug.Log(item);
        //}
        //Debug.Log(playerInput.devices);
        //for (int i = 0; i < playerInput.devices.Count; i++)
        //{
        //    Debug.Log(playerInput.devices[i]);
        //    Debug.Log(playerInput.devices[i].deviceId);
        //}

        if (!minigameStarted) MinigameStart();
    }
    void OnPlayerLeft(PlayerInput playerInput)
    {
        Players.Remove(playerInput.gameObject);
        Debug.Log($"{playerInput} has left");
    }

    public void ChangeScene(int scene)
    {
        SceneManager.LoadScene(scene);
    }
    public void ChangeScene()
    {
        SceneManager.LoadScene(0);
    }

    public void MinigameStart()
    {
        Debug.Log("MinigameStart");
        if (PlayerInputManager.instance.playerCount == 0) PlayerInputManager.instance.JoinPlayer(controlScheme: "Keyboard&Mouse");
        PlayerInputManager.instance.EnableJoining();

        OnMinigameStart?.Invoke();
        allowDebugKeys = true;
        foreach (var item in MinigameBehaviours)
        {
            item.SetActive(true);
        }
    }
    public void MinigameEnd()
    {
        Debug.Log("MinigameEnd");
        OnMinigameEnd?.Invoke();
        Invoke(nameof(ChangeScene), 5);
    }

    void DefaultPlacePlayers(GameObject[] players = null)
    {
        players ??= Players.ToArray();

        foreach (var player in players)
        {
            if (player.GetComponent<PlayerInput>().currentControlScheme == "Keyboard&Mouse")
            {
                Host = player;
                GeneralSpawner.Instance.PlaceObject(player, GeneralSpawner.Instance.spawnHost);
            }
            else
            {
                GeneralSpawner.Instance.PlaceObject(player, GeneralSpawner.Instance.spawnPlayers);
                Participants.Add(player);
                Host.GetComponent<PlayerInput>().camera.stereoTargetEye = StereoTargetEyeMask.None;
            }
        }
    }

    void AllowKeyInputs() => allowDebugKeys = true;
}
