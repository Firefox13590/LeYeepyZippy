using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PreviewCamera : MonoBehaviour
{
    public static Action OnPreviewCameraEnded;

    [SerializeField] GameObject target;
    [SerializeField]
    GameObject[]
        objectsToActivate,
        objectsToDeactivate;
    [SerializeField] bool destroyObject = false;

    Animator anim;
    Camera cam;

    private void Awake()
    {
        if (CompareTag("Untagged")) tag = "MinigameBehaviour";

        if (target == null) target = gameObject;
        cam = target.GetComponent<Camera>();
        anim = target.GetComponent<Animator>();
        //Debug.Log(target);
        //Debug.Log(anim);
        //Debug.Log(cam);

        if (anim == null)
        {
            Debug.Log("Animator absent");
            //OnPreviewCameraEnded?.Invoke();
            //enabled = false;
            EndPreview();
        }
    }
    // Update is called once per frame
    //void Update()
    //{
    //    //Debug.Log(anim.GetCurrentAnimatorStateInfo(0).normalizedTime);
    //    if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
    //    {
    //        foreach (var item in objectsToActivate)
    //        {
    //            item.SetActive(true);
    //        }
    //        foreach (var item in objectsToDeactivate)
    //        {
    //            item.SetActive(false);
    //        }

    //        GameManager.Instance.MinigameStart();

    //        if (destroyObject)
    //            Destroy(target.gameObject);
    //        else
    //        {
    //            //GetComponent<Camera>().enabled = false;
    //            anim.enabled = false;
    //            Debug.Log(PlayerInputManager.instance.playerCount);
    //        }
    //        //OnPreviewCameraEnded?.Invoke();
    //        EndPreview();
    //    }
    //}



    public void EndPreview()
    {
        //Debug.Log(anim);
        //Debug.Log(cam);
        foreach (var item in objectsToActivate)
        {
            item.SetActive(true);
        }
        foreach (var item in objectsToDeactivate)
        {
            item.SetActive(false);
        }
        //if (anim != null) anim.enabled = false;
        //if (cam != null) cam.depth = -1;
        anim.enabled = false;
        cam.depth = -1;

        OnPreviewCameraEnded?.Invoke();
        if (destroyObject)
            Destroy(target);
        else
            enabled = false;
    }
}
