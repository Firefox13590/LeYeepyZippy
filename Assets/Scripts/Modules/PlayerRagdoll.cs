using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRagdoll : MonoBehaviour
{
    [Header("Affectation dans l'inspecteur")]
    public float mvtSpeed = 5;

    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Ragdoll();
        Invoke(nameof(Death), 30);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Death")) Ragdoll();
    }



    void Ragdoll()
    {
        rb.constraints = RigidbodyConstraints.None;

        Vector3 ragdollForce, ragdollTorque;
        ragdollForce = new Vector3(
            Random.Range(1f, 10f),
            Random.Range(1f, 10f),
            Random.Range(1f, 10f));
        //Debug.Log(ragdollForce);
        //rb.AddForce(ragdollForce * mvtSpeed, ForceMode.Impulse);
        rb.AddForce(ragdollForce, ForceMode.Impulse);
        //rb.AddForce(ragdollForce);

        ragdollTorque = new Vector3(
            Random.Range(1f, 10f),
            Random.Range(1f, 10f),
            Random.Range(1f, 10f));
        //Debug.Log(ragdollTorque);
        //rb.AddTorque(ragdollTorque * mvtSpeed, ForceMode.Impulse);
        rb.AddTorque(ragdollTorque, ForceMode.Impulse);
        //rb.AddTorque(ragdollTorque);
    }
    void Death()
    {
        Destroy(gameObject);
    }
}
