using Data;
using NaughtyAttributes;
using System;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;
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
    bool canMove = true;
    [SerializeField, ReadOnly]
    int playerIndex;

    Camera cam;
    Rigidbody rb;
    PlayerInput pi;
    InputAction moveAction, lookAction, interactAction;
    Vector3 moveInput, lookInput;
    float interactInput;
    RaycastHit hit;
    bool isDead = false;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        cam = transform.GetChild(0).GetComponent<Camera>();
        rb = GetComponent<Rigidbody>();
        pi = GetComponent<PlayerInput>();

        //Debug.Log(pi.playerIndex);
        //Debug.Log(GetComponent<PlayerInput>().currentControlScheme);

        if (pi.currentControlScheme == "Keyboard&Mouse")
        {
            //GeneralSpawner.Instance.PlaceObject(gameObject, new Vector3(12, 11.5f, 0));
            //GeneralSpawner.Instance.PlaceObject(gameObject, GeneralSpawner.Instance.spawnHost);
            isHost = true;
            if (transform.childCount > 1) transform.GetChild(1).gameObject.SetActive(false);
        }
        else
        {
            //GeneralSpawner.Instance.PlaceObject(gameObject, new Vector3(Random.Range(-3, 4), 5, Random.Range(-3, 4)));
            //GeneralSpawner.Instance.PlaceObject(gameObject, GeneralSpawner.Instance.spawnPlayers);
            cam.targetDisplay = 1;
            if (transform.childCount > 1)
            {
                cam = transform.GetChild(1).GetComponent<XROrigin>().Camera;
                transform.GetChild(0).gameObject.SetActive(false);
            }
        }
    }
    private void Start()
    {
        //moveAction = InputSystem.actions.FindAction("Player/Move");
        //lookAction = InputSystem.actions.FindAction("Player/Look");
        //interactAction = InputSystem.actions.FindAction("Player/Interact");
        moveAction = pi.actions.FindAction("Player/Move");
        lookAction = pi.actions.FindAction("Player/Look");
        interactAction = pi.actions.FindAction("Player/Interact");
        //if (playerIndex == 0)
        //{
        //    GeneralSpawner.Instance.PlaceObject(gameObject, new Vector3(12, 11.5f, 0));
        //    isHost = true;
        //}
        //else
        //{
        //    GeneralSpawner.Instance.PlaceObject(gameObject, new Vector3(Random.Range(-3, 4), 5, Random.Range(-3, 4)));
        //}

        //if (pi.currentControlScheme == "Keyboard&Mouse")
        //{
        //    //GeneralSpawner.Instance.PlaceObject(gameObject, new Vector3(12, 11.5f, 0));
        //    //GeneralSpawner.Instance.PlaceObject(gameObject, GeneralSpawner.Instance.spawnHost);
        //    isHost = true;
        //    if (transform.childCount > 1) transform.GetChild(1).gameObject.SetActive(false);
        //}
        //else
        //{
        //    //GeneralSpawner.Instance.PlaceObject(gameObject, new Vector3(Random.Range(-3, 4), 5, Random.Range(-3, 4)));
        //    //GeneralSpawner.Instance.PlaceObject(gameObject, GeneralSpawner.Instance.spawnPlayers);
        //    cam.targetDisplay = 1;
        //    if (transform.childCount > 1)
        //    {
        //        cam = transform.GetChild(1).GetComponent<XROrigin>().Camera;
        //        transform.GetChild(0).gameObject.SetActive(false);
        //    }
        //}
        //cam.targetDisplay = playerIndex;
    }
    private void OnEnable()
    {
        GameManager.OnMinigameEnd += () => canMove = false;
    }
    private void OnDisable()
    {
        GameManager.OnMinigameEnd -= () => canMove = false;
    }
    // Update is called once per frame
    void Update()
    {
        if (debugMode)
        {
            Debug.DrawLine(cam.transform.position, cam.transform.position + cam.transform.forward * interactRange, Color.red);
        }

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

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, interactRange))
        {
            //Debug.Log(hit.collider.gameObject, hit.collider.gameObject);
            if (hit.collider.TryGetComponent(out InteractionObject interObj))
            {
                //Debug.Log(hit.collider.gameObject, hit.collider.gameObject);
                if (interObj.interaction == Interaction.BoutonPlateforme)
                {
                    MarioParty.Instance.boutonHighlight = hit.collider.gameObject;
                    //Debug.Log(MarioParty.Instance.boutonHighlight, this);
                }

                if (interactInput > .1f) interObj.Interact();
            }
            else
            {
                if (isHost)
                {
                    MarioParty.Instance.boutonHighlight = null;
                    //Debug.Log("no more highlight");
                }
            }
        }
        else
        {
            if (isHost)
            {
                MarioParty.Instance.boutonHighlight = null;
                //Debug.Log("no more highlight");
            }
        }
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(moveInput.x, rb.linearVelocity.y, moveInput.z);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Death"))
        {
            if (!isDead) OnPlayerDeath?.Invoke(gameObject);
            isDead = true;
            Death();
        }
    }



    void Death()
    {
        //Destroy(gameObject);
        GeneralSpawner.Instance.SpawnObject(1, transform.position + new Vector3(0, 3));
        GeneralSpawner.Instance.PlaceObject(gameObject, -1, true);
    }
}
