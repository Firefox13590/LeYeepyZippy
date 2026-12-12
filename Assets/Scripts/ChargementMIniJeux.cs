using Data;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;

public class ChargementMIniJeux : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var item in InputSystem.devices)
        {
            Debug.Log(item);
            Debug.Log(item.description);
        }

        Debug.Log(XRController.leftHand);
        Debug.Log(XRController.rightHand);
    }

    public void LoadDuel()
    {
        //SceneManager.LoadScene((int)SceneType.Duel);
    }

    public void LoadMario()
    {
        SceneManager.LoadScene((int)SceneType.MarioParty);
    }

    public void LoadCrusher()
    {
        SceneManager.LoadScene((int)SceneType.Crusher);
    }

    public void LoadSniper()
    {
        SceneManager.LoadScene((int)SceneType.CPOCC);
    }
}
