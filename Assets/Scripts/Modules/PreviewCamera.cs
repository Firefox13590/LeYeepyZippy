using System;
using UnityEngine;

public class PreviewCamera : MonoBehaviour
{
    public static Action OnPreviewCameraEnded;

    [SerializeField] GameObject target;
    [SerializeField]
    GameObject[]
        objectsToActivate,
        objectsToDeactivate;
    [SerializeField]
    bool
        destroyObject = false,
        fireManually = false;

    Animator anim;
    Camera cam;

    private void Awake()
    {

        if (target == null) target = gameObject;
        //if (CompareTag("Untagged")) target.tag = "MinigameBehaviour";

        cam = target.GetComponent<Camera>();
        anim = target.GetComponent<Animator>();
        //Debug.Log(target);
        //Debug.Log(anim);
        //Debug.Log(cam);
    }
    private void Start()
    {
        if (anim == null && !fireManually)
        {
            //Debug.Log("Animator absent");
            EndPreview();
        }
        else
        {
            if (anim.enabled == false) anim.enabled = true;
        }
    }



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
        if (anim != null) anim.enabled = false;
        if (cam != null) cam.depth = -1;
        //anim.enabled = false;
        //cam.depth = -1;

        OnPreviewCameraEnded?.Invoke();
        if (destroyObject)
            Destroy(target);
        else
            enabled = false;
    }
}
