using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TutoCrusher : MonoBehaviour {

    public GameObject pcCanvas;
    public GameObject vrCanvas;

    public Sprite[] images;

    public float attenteAnim = 14f;
    public float vitesseAnim = 0.1f;

    void Start()
    {
        StartCoroutine(JouerAnimation());
    }

    IEnumerator JouerAnimation()
    {
        //Aled

        yield return new WaitForSeconds(attenteAnim);


        GameObject imagePC = new GameObject("Image PC");
        imagePC.transform.SetParent(pcCanvas.transform, false);

        Image tutoSpritePC = imagePC.AddComponent<Image>();


        GameObject imageVR = new GameObject("Image VR");
        imageVR.transform.SetParent(vrCanvas.transform, false);

        Image tutoSpriteVR = imageVR.AddComponent<Image>();

        

        for (int i = 0; i < images.Length; i++)
        {
            tutoSpritePC.sprite = images[i];


            tutoSpriteVR.sprite = images[i];

            yield return new WaitForSeconds(vitesseAnim);
        }
        Destroy(imagePC);

        
        Destroy(imageVR);
    }
}
