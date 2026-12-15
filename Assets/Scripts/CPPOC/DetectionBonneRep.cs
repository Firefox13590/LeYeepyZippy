using UnityEngine;

public class DetectionBonneRep : MonoBehaviour
{
    public Collider
        collBonneRep,
        collMauvaiseRep;

    public Compteur compteur;

    private void OnTriggerEnter(Collider other)
    {
        compteur.UpdateCompteur();

        //if (other.gameObject.TryGetComponent<PlayerControls>(out PlayerControls _))
        //{
        //    compteur.UpdateCompteur();
        //}
    }
}
