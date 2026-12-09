using Data;
using System.Collections;
using TMPro;
using Unity.Multiplayer.Center.Common;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static System.Net.Mime.MediaTypeNames;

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



    void question1()
    {
        string question1 = "Pourquoi Mario est cool?";
        string[] rep1, rep2;
        int indexbonnereponse;

        Debug.Log(questions[0].question);
        Debug.Log(questions[0].reponses[0]);
        Debug.Log(questions[0].indexBonneReponse);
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

    public void choisQuestionMario()
    {
        questionPosition = 0;
        Debug.Log(questionPosition);
        Debug.Log("Mario");
        GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
        port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[0].question;
        port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[0].reponses[0];
        port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[0].reponses[1];
    }

    public void choisQuestionSteve()
    {
        questionPosition = 1;
        Debug.Log(questionPosition);
        Debug.Log("Steve");
        GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
        port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[1].question;
        port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[1].reponses[0];
        port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[1].reponses[1];
    }
    public void choisQuestionSpider()
    {
        questionPosition = 2;
        Debug.Log(questionPosition);
        Debug.Log("Spider");
        GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
        port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[2].question;
        port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[2].reponses[0];
        port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[2].reponses[1];
    }

    public void choixQuestionMontagne()
    {
        questionPosition = 3;
        Debug.Log(questionPosition);
        Debug.Log("Spider");
        GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
        port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[3].question;
        port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[3].reponses[0];
        port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[3].reponses[1];
    }

    public void choixQuestionPlanete()
    {
        questionPosition = 4;
        Debug.Log(questionPosition);
        Debug.Log("Spider");
        GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
        port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[4].question;
        port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[4].reponses[0];
        port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[4].reponses[1];
    }

    public void choixQuestionOcean()
    {
        questionPosition = 5;
        Debug.Log(questionPosition);
        Debug.Log("Spider");
        GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
        port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[5].question;
        port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[5].reponses[0];
        port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[5].reponses[1];
    }

    public void choixQuestionCapitale()
    {
        questionPosition = 6;
        Debug.Log(questionPosition);
        Debug.Log("Spider");
        GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
        port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[6].question;
        port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[6].reponses[0];
        port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[6].reponses[1];
    }

    public void choixQuestionOlympique()
    {
        questionPosition = 7;
        Debug.Log(questionPosition);
        Debug.Log("Spider");
        GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
        port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[7].question;
        port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[7].reponses[0];
        port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[7].reponses[1];
    }

    public void choixQuestionPlateforme()
    {
        questionPosition = 8;
        Debug.Log(questionPosition);
        Debug.Log("Spider");
        GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
        port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[8].question;
        port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[8].reponses[0];
        port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[8].reponses[1];
    }

    public void choixQuestion(int position)
    {
        if (cooldown == 0)
        {
            questionPosition = position;
            Debug.Log(questionPosition);
            Debug.Log("Spider");
            GameObject port = Instantiate(GAquestions, new Vector3(1.99f, 0, 3f), Quaternion.identity);
            port.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = questions[questionPosition].question;
            port.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = questions[questionPosition].reponses[0];
            port.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = questions[questionPosition].reponses[1];
            //StartCoroutine(delayBouton());
            cooldown = cooldownValue;
        }
    }

    IEnumerator delayBouton()
    {
        yield return new WaitForSeconds(2f);
    }
}

