using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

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
        target ??= gameObject;
        cam = target.GetComponent<Camera>();
        anim = target.GetComponent<Animator>();
        if (anim == null)
        {
            //OnPreviewCameraEnded?.Invoke();
            //enabled = false;
            EndPreview();
        }
    }
    private void Start()
    {
        Debug.Log(PlayerInputManager.instance.playerCount);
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
        //if (cam != null) cam.GetUniversalAdditionalCameraData().pr = -1;

        OnPreviewCameraEnded?.Invoke();
        if (destroyObject)
            Destroy(target.gameObject);
        else
            enabled = false;
    }
}
