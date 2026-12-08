using UnityEngine;

public class Crusher : MonoBehaviour
{


    public GameObject Map1;
    public GameObject Map2;

    public GameObject Map3;
    public GameObject Map4;
    
    public GameObject Map5;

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


    }
}
