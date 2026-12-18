using Data;
using System;
using UnityEngine;

public class InteractionObject : MonoBehaviour
{
    //public static Action<Interaction> OnInteract;
    public static Action<Interaction, GameObject> OnInteract;

    public Interaction interaction;



    public void Interact()
    {
        //OnInteract?.Invoke(interaction);
        OnInteract?.Invoke(interaction, gameObject);
    }
}
