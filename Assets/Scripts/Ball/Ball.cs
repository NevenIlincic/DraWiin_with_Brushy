using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{

    private Vector3 initialPosition;
    private Rigidbody rb;

    private void Awake()
    {
        initialPosition = transform.position;
        rb = gameObject.GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (InputHandlerService.Current.GetClearAction())
        {
            ResetBallPosition();
        }
    }

    private void ResetBallPosition()
    {
        gameObject.transform.position = initialPosition;
        rb.velocity = Vector3.zero;
        Debug.Log("OVDE");
    }
}
