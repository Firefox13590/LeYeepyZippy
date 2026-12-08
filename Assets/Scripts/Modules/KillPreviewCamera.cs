using UnityEngine;

public class KillPreviewCamera : MonoBehaviour
{
    public GameObject[]
        objectsToActivate,
        objectsToDeactivate;
    public bool dontKill = false;

    Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(anim.GetCurrentAnimatorStateInfo(0).normalizedTime);
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            foreach (var item in objectsToActivate)
            {
                item.SetActive(true);
            }
            foreach (var item in objectsToDeactivate)
            {
                item.SetActive(false);
            }

            GameManager.Instance.MinigameStart();

            if (!dontKill)
                Destroy(gameObject);
            else
                GetComponent<Camera>().enabled = false;
        }
    }
}
