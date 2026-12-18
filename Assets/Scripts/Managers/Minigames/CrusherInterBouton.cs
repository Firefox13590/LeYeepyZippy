using UnityEngine;

public class MovementBlock : MonoBehaviour
{



    public Transform piques;
    public Transform bouton;



    public float vitesseY = 1f;
    public float distanceMax = 120.5f;

    private bool btnAppuye;

    private float YInitial;



    void Start()
    {
        YInitial = piques.position.y;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == bouton || hit.transform.IsChildOf(bouton))
                {

                    btnAppuye = true;
                }


            }

        }

        if (Input.GetMouseButtonUp(0))
        {
            btnAppuye = false;
        }

        if (btnAppuye == true)
        {
            Vector3 positionPiques = piques.position;

            float plusBasY = YInitial - distanceMax;

            positionPiques.y = Mathf.Max(
                plusBasY,
                positionPiques.y - vitesseY * Time.deltaTime
            );



            piques.position = positionPiques;
        }
    }
}
