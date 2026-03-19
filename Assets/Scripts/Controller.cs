using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller : MonoBehaviour
{
    [SerializeField] private float torque = 10f;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
       if(Input.GetKey(KeyCode.A))
        {
            rb.AddTorque(torque);
        } 
        else if( Input.GetKey(KeyCode.D))
        {
            rb.AddTorque(-torque);
        }
    }
}
