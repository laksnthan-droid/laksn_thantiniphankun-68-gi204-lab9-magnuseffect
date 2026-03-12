using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float angularSpeed;
    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame

    void FixedUpdate()
    {
        if (Keyboard.current.aKey.IsPressed())
        {
            rb.angularVelocity = new Vector3(0, angularSpeed, 0);
        }
    }

    void Update()
    {
        
    }
}
