using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipe : MonoBehaviour
{
    [SerializeField] private string ballTag;
    private bool isCompleted = false;

    public event Action OnCompleted;
    private void TriggerOnCompleted() => OnCompleted?.Invoke();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(ballTag))
        {
            if (!isCompleted)
            {
                Debug.Log(ballTag);
                isCompleted = true;
                TriggerOnCompleted();
            }
        }
    }
}
