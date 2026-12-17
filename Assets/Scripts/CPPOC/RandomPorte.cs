using Data;
using TMPro;
using UnityEngine;

public class RandomPorte : MonoBehaviour
{
    //public GameObject questions;
    public TMP_Text question;
    public TMP_Text rep1;
    public TMP_Text rep2;

    public GameObject GAquestions;
    public static int questionPosition = 0;
    public int[] nombreQuestion;

    public int compteur = 0;
    public float cooldownValue = 1;


    Question[] questions;
    float cooldown = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        question = GetComponent<TMP_Text>();
        rep1 = GetComponent<TMP_Text>();
        rep2 = GetComponent<TMP_Text>();

        questions = new Question[9]
        {
            new Question("Pourquoi Mario est cool?", new string[] {"Il est rouge", "Il est vert"}, 0),
            new Question("Qui est Steve?", new string[] {"The guy from Fortnite", "Le gars de Minecraft"}, 0),
            new Question("Spider-Man:...", new string[] {"Never Home", "No Way Home"}, 1),
            new Question("Quel est la plus grande montagne?", new string[] {"Burj Kahlifa", "Mont Everest"}, 1),
            new Question("Quelle est la plus grande planète?", new string[] {"Jupiter", "Ta mère"}, 0),
            new Question("Le plus grand océan?", new string[] {"La fuite d'eau de Maisonneuve", "Océan Pacifique"}, 1),
            new Question("Quelle est la capitale du Canada?", new string[] {"Québéec", "Ottawa"}, 1),
            new Question("Quand était les Olympiques de Montréal?", new string[] {"1969", "1967"}, 1),
            new Question("Le nom de la plateforme la plus populaire de streaming?", new string[] {"Twitch", "Bilibili"}, 0),
        };
    }

    // Update is called once per frame
    void Update()
    {
        //Invoke("spawnPorte", 1f);
        if (cooldown > 0)
        {
            cooldown = Mathf.Max(0, cooldown - Time.deltaTime);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("trigger") && compteur < 5)
        {
            GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
            port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[questionPosition].question;
            port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[questionPosition].reponses[0];
            port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[questionPosition].reponses[1];
            compteur++;
        }
    }



    public void ChoixQuestion(int position)
    {
        if (cooldown == 0)
        {
            GameObject[] portes = new GameObject[2];
            Vector3[] posPortes = new Vector3[2];
            questionPosition = position;
            Debug.Log(questionPosition);
            //Debug.Log("Spider");

            GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
            port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[questionPosition].question;
            port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[questionPosition].reponses[0];
            port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[questionPosition].reponses[1];

            for (int i = 0; i < 2; i++)
            {
                portes[i] = port.transform.GetChild(i + 1).gameObject;
                posPortes[i] = portes[i].transform.localPosition;
            }

            if (questions[questionPosition].indexBonneReponse == 0)
            {
                portes[0].transform.localPosition = posPortes[1];
                portes[1].transform.localPosition = posPortes[0];
            }

            //StartCoroutine(delayBouton());
            cooldown = cooldownValue;
        }
    }
}

