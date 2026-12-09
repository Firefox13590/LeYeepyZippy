using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ApparaitreCanva : MonoBehaviour
{
    public GameObject canva;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Invoke(nameof(apparaitreCanva), 6f);
    }

    void apparaitreCanva()
    {
        canva.SetActive(true);
        Debug.Log("CANVAAPPRAITRE");
    }
}
