using Data;
using UnityEngine;
using UnityEngine.InputSystem;

public class CrusherInterBouton : MonoBehaviour
{
    public Transform
        piques,
        bouton;
    public float
        vitesseY = 1f,
        distanceMax = 120.5f,
        YInitial;

    private bool btnAppuye = false;
    GameObject hote;



    void Start()
    {
        YInitial = piques.position.y;
        hote = GameManager.Instance.host;
    }
    private void OnEnable()
    {
        InteractionObject.OnInteract += CommenceDescente;
        GameManager.OnMinigameEnd += OnMinigameEnd;
    }
    private void OnDisable()
    {
        InteractionObject.OnInteract -= CommenceDescente;
        GameManager.OnMinigameEnd -= OnMinigameEnd;
    }
    void Update()
    {
        if (Physics.Raycast(
            hote.GetComponent<PlayerInput>().camera.transform.position,
            hote.GetComponent<PlayerInput>().camera.transform.forward,
            out RaycastHit hit,
            hote.GetComponent<PlayerControls>().interactRange))
        {
            if (hit.collider.transform == bouton) bouton.gameObject.layer = 10;
            else bouton.gameObject.layer = 0;
        }
        if (btnAppuye)
        {
            Vector3 positionPiques = piques.position;
            float plusBasY = YInitial - distanceMax;

            positionPiques.y = Mathf.Max(
                plusBasY,
                positionPiques.y - vitesseY * Time.deltaTime
            );

            piques.position = positionPiques;

            if (piques.position.y == plusBasY)
            {
                btnAppuye = false;
                GameManager.Instance.MinigameEnd();
            }
        }
    }



    void CommenceDescente(Interaction interaction, GameObject btn)
    {
        btnAppuye = true;
        GetComponent<Crusher>().AllowWatchPosUpdate();
    }
    void OnMinigameEnd()
    {
        btnAppuye = false;
        Destroy(bouton.gameObject);
    }
}
