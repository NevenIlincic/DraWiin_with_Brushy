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
        gameObject.transform.rotation = Quaternion.identity;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
