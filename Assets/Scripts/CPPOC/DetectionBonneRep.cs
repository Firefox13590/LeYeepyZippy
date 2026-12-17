using UnityEngine;

public class DetectionBonneRep : MonoBehaviour
{
    public Collider
        collBonneRep,
        collMauvaiseRep;
    public Compteur compteur;

    private void Start()
    {
        compteur = GameManager.Instance.MinigameBehaviours.Find((mb) => mb.GetComponent<Compteur>() != null).GetComponent<Compteur>();
    }
    private void OnTriggerExit(Collider other)
    {
        //if (other.name.StartsWith("Cube"))
        //{
        //    Debug.Log("hit cube");
        //    compteur.UpdateCompteur();
        //}
        if (other.gameObject.GetComponent<PlayerControls>() != null)
        {
            compteur.UpdateCompteur();
        }
    }
}
