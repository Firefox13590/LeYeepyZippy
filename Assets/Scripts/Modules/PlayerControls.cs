using Data;
using System;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using ReadOnlyAttribute = NaughtyAttributes.ReadOnlyAttribute;

public class PlayerControls : MonoBehaviour
{
    public static Action<GameObject> OnPlayerDeath;

    [Header("Affectation dans l'inspecteur")]
    public bool isHost = false;
    public float mvtSpeed = 5, rotSpeed = .1f;
    public float interactRange = 3;
    public bool debugMode = false;

    [Header("Visualisation des variables")]
    [SerializeField, ReadOnly]
    bool canMove = false;
    [SerializeField, ReadOnly]
    int playerIndex;

    Camera cam;
    Rigidbody rb;
    PlayerInput pi;
    InputAction moveAction, lookAction, interactAction;
    Vector3 moveInput, lookInput;
    float interactInput;
    RaycastHit hit;
    bool
        isDead = false,
        usePcControls = true;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        cam = transform.GetChild(0).GetComponent<Camera>();
        rb = GetComponent<Rigidbody>();
        pi = GetComponent<PlayerInput>();

        if (pi.currentControlScheme == "Keyboard&Mouse")
        {
            //GeneralSpawner.Instance.PlaceObject(gameObject, new Vector3(12, 11.5f, 0));
            //GeneralSpawner.Instance.PlaceObject(gameObject, GeneralSpawner.Instance.spawnHost);

            isHost = true;
            //cam.targetDisplay = 1;
            cam.stereoTargetEye = StereoTargetEyeMask.None;
            if (transform.childCount > 1)
            {
                transform.GetChild(1).gameObject.SetActive(false); // xr origin (joueur vr)
                transform.GetChild(3).gameObject.SetActive(false); // model participant (joueur vr)
            }

            moveAction = pi.actions.FindAction("Player/Move");
            lookAction = pi.actions.FindAction("Player/Look");
            interactAction = pi.actions.FindAction("Player/Interact");
        }
        else
        {
            //GeneralSpawner.Instance.PlaceObject(gameObject, new Vector3(Random.Range(-3, 4), 5, Random.Range(-3, 4)));
            //GeneralSpawner.Instance.PlaceObject(gameObject, GeneralSpawner.Instance.spawnPlayers);

            usePcControls = false;
            if (transform.childCount > 1)
            {
                cam = transform.GetChild(1).GetComponent<XROrigin>().Camera;
                transform.GetChild(0).gameObject.SetActive(false); // camera hote (joueur pc)
                transform.GetChild(2).gameObject.SetActive(false); // model hote (joueur pc)
            }
        }
        //cam.GetUniversalAdditionalCameraData().cameraStack.Add(GameManager.Instance.Cameras.Find((cam) => cam.name == "CameraCanvas"));
        cam.GetUniversalAdditionalCameraData().cameraStack.Add(GameManager.Instance.cameraOverlay);
    }
    private void OnEnable()
    {
        GameManager.OnMinigameStart += OnMinigameStart;
        GameManager.OnMinigameEnd += OnMinigameEnd;
    }
    private void OnDisable()
    {
        GameManager.OnMinigameStart -= OnMinigameStart;
        GameManager.OnMinigameEnd -= OnMinigameEnd;
    }
    private void Start()
    {
        Debug.Log("currentControlScheme: " + pi.currentControlScheme);
    }
    // Update is called once per frame
    void Update()
    {
        if (debugMode)
        {
            Debug.DrawLine(cam.transform.position, cam.transform.position + cam.transform.forward * interactRange, Color.red);
        }

        if (usePcControls)
        {
            moveInput = (canMove) ?
            (transform.forward * moveAction.ReadValue<Vector2>().y + transform.right * moveAction.ReadValue<Vector2>().x) * mvtSpeed
            : Vector3.zero;
            lookInput =
                new Vector3(-lookAction.ReadValue<Vector2>().y, lookAction.ReadValue<Vector2>().x, 0) * rotSpeed;
            interactInput = interactAction.ReadValue<float>();

            transform.Rotate(0, lookInput.y, 0);

            cam.transform.Rotate(lookInput.x, 0, 0);
            cam.transform.localRotation =
                new(Mathf.Clamp(cam.transform.localRotation.x, Quaternion.Euler(-90, 0, 0).x, Quaternion.Euler(90, 0, 0).x),
                cam.transform.localRotation.y,
                cam.transform.localRotation.z,
                cam.transform.localRotation.w);
        }

        if (Vector3.Distance(Vector3.zero, gameObject.transform.position) > 1000)
        {
            GeneralSpawner.Instance.PlaceObject(gameObject, -1, true);
            rb.linearVelocity = Vector3.zero;
        }

        InteractionHandler();
    }
    private void FixedUpdate()
    {
        if (usePcControls)
        {
            rb.linearVelocity = new Vector3(moveInput.x, rb.linearVelocity.y, moveInput.z);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Death") ||
            collision.gameObject.name == "VictoireCrusher")
        {
            Death();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Piques")
        {
            Death();
        }
    }



    void Death()
    {
        if (!isDead) OnPlayerDeath?.Invoke(gameObject);
        isDead = true;
        if (GameManager.Instance.sceneType == SceneType.MarioParty)
        {
            GeneralSpawner.Instance.SpawnObject(1, transform.position + new Vector3(0, 3));
            GeneralSpawner.Instance.PlaceObject(gameObject, -1, true);
        }
        else if (GameManager.Instance.sceneType == SceneType.Crusher)
        {
            GeneralSpawner.Instance.PlaceObject(gameObject, GeneralSpawner.Instance.spawnHost);
            GameManager.Instance.MinigameEnd();
        }
    }
    void InteractionHandler()
    {
        if (GameManager.Instance.sceneType == SceneType.MarioParty && isHost) MarioParty.Instance.boutonHighlight = null;
        //switch (GameManager.Instance.sceneType)
        //{
        //    case SceneType.MarioParty:
        //        if (isHost) MarioParty.Instance.boutonHighlight = null;
        //        break;
        //}

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, interactRange))
        {
            //Debug.Log(hit.collider.gameObject, hit.collider.gameObject);
            if (hit.collider.TryGetComponent(out InteractionObject interObj))
            {
                ////Debug.Log(hit.collider.gameObject, hit.collider.gameObject);
                if (interObj.interaction == Interaction.Bouton)
                {
                    if (GameManager.Instance.sceneType == SceneType.MarioParty && isHost)
                    {
                        MarioParty.Instance.boutonHighlight = hit.collider.gameObject;
                        //Debug.Log(MarioParty.Instance.boutonHighlight, this);
                    }
                }

                if (interactInput > .1f) interObj.Interact();
            }
        }
    }
    void OnMinigameStart()
    {
        canMove = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.linearVelocity = Vector3.zero;
    }
    void OnMinigameEnd()
    {
        canMove = isDead = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }
}
