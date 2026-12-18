using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class Crusher : MonoBehaviour
{
    //Les gameobject pour randomiser l'emplacemment des maps au début
    public GameObject[] maps = new GameObject[5];

    // Pour que la watchtower soit dépendente émotionnellemment au joueur telle une romance toxique
    public Transform joueur;
    public Transform watchtower;
    public AudioSource sonVictoire;

    // Pour faire apparaitre les bloques verts qui cachent l'atrocité que sont les maps quand on les voit en dessous
    public GameObject[] victoiresCrushers = new GameObject[4];

    public float offsetPiques = -22.46f;
    bool canUpdateWatchPos = false;

    private void Awake()
    {
        //Debug.Log(maps.Length);
        int randomCrusher = Random.Range(0, 5);
        int mapsLeft2Place = 5;

        while (mapsLeft2Place > 0)
        {
            //Debug.Log(randomCrusher);
            maps[randomCrusher].transform.position = new Vector3(0, randomCrusher * 25, 0);
            randomCrusher = (randomCrusher >= maps.Length - 1) ? 0 : randomCrusher + 1;
            //Debug.Log(randomCrusher);
            mapsLeft2Place--;
        }

        foreach (var vic in victoiresCrushers)
        {
            vic.SetActive(false);
        }
    }
    private void OnEnable()
    {
        GameManager.OnMinigameEnd += DisAllowWatchPosUpdate;
    }
    private void OnDisable()
    {
        GameManager.OnMinigameEnd -= DisAllowWatchPosUpdate;
    }
    void Start()
    {
        //Debug.Log(watchtower.position);

        for (int i = 0; i < GameManager.Instance.Players.Count; i++)
        {
            if (GameManager.Instance.Players[i].GetComponent<PlayerInput>().currentControlScheme != "Keyboard&Mouse")
            {
                joueur = GameManager.Instance.Players[i].transform;
                break;
            }
        }
        if (joueur == null) joueur = GetComponent<CrusherInterBouton>().piques;



        //if (randomCrusher == 1)
        //{
        //    Map1.transform.position = new Vector3(0, 0, 0);
        //    Map2.transform.position = new Vector3(0, 25, 0);
        //    Map3.transform.position = new Vector3(0, 50, 0);
        //    Map4.transform.position = new Vector3(0, 75, 0);
        //    Map5.transform.position = new Vector3(0, 100, 0);
        //}

        //else if (randomCrusher == 2)
        //{
        //    Map1.transform.position = new Vector3(0, 25, 0);
        //    Map2.transform.position = new Vector3(0, 50, 0);
        //    Map3.transform.position = new Vector3(0, 75, 0);
        //    Map4.transform.position = new Vector3(0, 100, 0);
        //    Map5.transform.position = new Vector3(0, 0, 0);
        //}

        //else if (randomCrusher == 3)
        //{
        //    Map1.transform.position = new Vector3(0, 50, 0);
        //    Map2.transform.position = new Vector3(0, 75, 0);
        //    Map3.transform.position = new Vector3(0, 100, 0);
        //    Map4.transform.position = new Vector3(0, 0, 0);
        //    Map5.transform.position = new Vector3(0, 25, 0);
        //}

        //else if (randomCrusher == 4)
        //{
        //    Map1.transform.position = new Vector3(0, 75, 0);
        //    Map2.transform.position = new Vector3(0, 100, 0);
        //    Map3.transform.position = new Vector3(0, 0, 0);
        //    Map4.transform.position = new Vector3(0, 25, 0);
        //    Map5.transform.position = new Vector3(0, 50, 0);
        //}

        //else if (randomCrusher == 5)
        //{
        //    Map1.transform.position = new Vector3(0, 100, 0);
        //    Map2.transform.position = new Vector3(0, 0, 0);
        //    Map3.transform.position = new Vector3(0, 25, 0);
        //    Map4.transform.position = new Vector3(0, 50, 0);
        //    Map5.transform.position = new Vector3(0, 75, 0);
        //}


        //victoireCrusher1.SetActive(false);
        //victoireCrusher2.SetActive(false);

        //victoireCrusher3.SetActive(false);
        //victoireCrusher4.SetActive(false);
    }
    void Update()
    {
        if (canUpdateWatchPos)
        {
            Vector3 nouvellePosition = watchtower.position;
            nouvellePosition.y = (joueur.name == "Piques") ? joueur.position.y + offsetPiques : joueur.position.y;
            nouvellePosition.y = Mathf.Max(nouvellePosition.y, 0);
            watchtower.position = nouvellePosition;
            //Debug.Log(watchtower.position);

            for (int i = 0; i < victoiresCrushers.Length; i++)
            {
                if (joueur.position.y <= 100 - (i * 25 + 1) && victoiresCrushers[i].activeSelf == false)
                {
                    victoiresCrushers[i].SetActive(true);
                    sonVictoire.Play();
                }
            }
        }

        //if (joueur.position.y <= 99f && victoireCrusher1.activeSelf == false)
        //{
        //    victoireCrusher1.SetActive(true);
        //    sonVictoire.Play();
        //}
        //if (joueur.position.y <= 74f && victoireCrusher2.activeSelf == false)
        //{
        //    victoireCrusher2.SetActive(true);
        //    sonVictoire.Play();
        //}
        //if (joueur.position.y <= 49f && victoireCrusher3.activeSelf == false)
        //{
        //    victoireCrusher3.SetActive(true);
        //    sonVictoire.Play();
        //}
        //if (joueur.position.y <= 24f && victoireCrusher4.activeSelf == false)
        //{
        //    victoireCrusher4.SetActive(true);
        //    sonVictoire.Play();
        //}
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("VictoireCrusher") || other.gameObject.name == "Piques")
        {
            //THIS IS THE ENNDD PLS PLSPL PSLS PLSPLSPLS WORK
            GameManager.Instance.MinigameEnd();
        }
    }



    public void AllowWatchPosUpdate()
    {
        canUpdateWatchPos = true;
        GeneralSpawner.Instance.PlaceObject(GameManager.Instance.host, GeneralSpawner.Instance.spawnHost);
    }
    void DisAllowWatchPosUpdate() => canUpdateWatchPos = false;
}