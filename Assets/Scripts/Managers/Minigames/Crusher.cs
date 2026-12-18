using UnityEngine;

public class Crusher : MonoBehaviour
{
    //Les gameobject pour randomiser l'emplacemment des maps au début
    public GameObject Map1;
    public GameObject Map2;
    public GameObject Map3;
    public GameObject Map4;
    public GameObject Map5;
    public GameObject[] maps = new GameObject[5];

    // Pour que la watchtower soit dépendente émotionnellemment au joueur telle une romance toxique
    public Transform joueur;
    public Transform watchtower;
    public AudioSource sonVictoire;

    // Pour faire apparaitre les bloques verts qui cachent l'atrocité que sont les maps quand on les voit en dessous

    public GameObject victoireCrusher1;
    public GameObject victoireCrusher2;
    public GameObject victoireCrusher3;
    public GameObject victoireCrusher4;

    void Start()
    {
        int randomCrusher = Random.Range(1, 6);



        if (randomCrusher == 1)
        {
            Map1.transform.position = new Vector3(0, 0, 0);

            Map2.transform.position = new Vector3(0, 25, 0);
            Map3.transform.position = new Vector3(0, 50, 0);
            Map4.transform.position = new Vector3(0, 75, 0);
            Map5.transform.position = new Vector3(0, 100, 0);
        }

        else if (randomCrusher == 2)
        {
            Map1.transform.position = new Vector3(0, 25, 0);

            Map2.transform.position = new Vector3(0, 50, 0);
            Map3.transform.position = new Vector3(0, 75, 0);
            Map4.transform.position = new Vector3(0, 100, 0);
            Map5.transform.position = new Vector3(0, 0, 0);
        }

        else if (randomCrusher == 3)
        {
            Map1.transform.position = new Vector3(0, 50, 0);

            Map2.transform.position = new Vector3(0, 75, 0);
            Map3.transform.position = new Vector3(0, 100, 0);
            Map4.transform.position = new Vector3(0, 0, 0);
            Map5.transform.position = new Vector3(0, 25, 0);
        }

        else if (randomCrusher == 4)
        {
            Map1.transform.position = new Vector3(0, 75, 0);

            Map2.transform.position = new Vector3(0, 100, 0);
            Map3.transform.position = new Vector3(0, 0, 0);
            Map4.transform.position = new Vector3(0, 25, 0);
            Map5.transform.position = new Vector3(0, 50, 0);
        }

        else if (randomCrusher == 5)
        {
            Map1.transform.position = new Vector3(0, 100, 0);

            Map2.transform.position = new Vector3(0, 0, 0);
            Map3.transform.position = new Vector3(0, 25, 0);
            Map4.transform.position = new Vector3(0, 50, 0);
            Map5.transform.position = new Vector3(0, 75, 0);
        }


        victoireCrusher1.SetActive(false);
        victoireCrusher2.SetActive(false);

        victoireCrusher3.SetActive(false);
        victoireCrusher4.SetActive(false);
    }


    void Update()
    {
        Vector3 nouvellePosition = watchtower.position;




        nouvellePosition.y = joueur.position.y;
        watchtower.position = nouvellePosition;



        if (joueur.position.y <= 99f && victoireCrusher1.activeSelf == false)
        {
            victoireCrusher1.SetActive(true);
            sonVictoire.Play();

        }



        if (joueur.position.y <= 74f && victoireCrusher2.activeSelf == false)
        {
            victoireCrusher2.SetActive(true);
            sonVictoire.Play();

        }


        if (joueur.position.y <= 49f && victoireCrusher3.activeSelf == false)
        {
            victoireCrusher3.SetActive(true);
            sonVictoire.Play();

        }



        if (joueur.position.y <= 24f && victoireCrusher4.activeSelf == false)
        {
            victoireCrusher4.SetActive(true);
            sonVictoire.Play();


        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("VictoireCrusher") || other.gameObject.name == "Pique")
        {
            //THIS IS THE ENNDD PLS PLSPL PSLS PLSPLSPLS WORK
            GameManager.Instance.MinigameEnd();


        }
    }

}
