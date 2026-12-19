using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipe : MonoBehaviour
{
    [SerializeField] private string ballTag;
    private bool isCompleted = false;

    [Header("Renderers")]
    [SerializeField] private MeshRenderer pipeMeshRenderer;

    [Header("Materials")]
    [SerializeField] private Material notCompletedMaterial;
    [SerializeField] private Material completedMaterial;

    public event Action OnCompleted;
    private void TriggerOnCompleted() => OnCompleted?.Invoke();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(ballTag))
        {
            if (!isCompleted)
            {
                isCompleted = true;
                pipeMeshRenderer.material = completedMaterial;
                TriggerOnCompleted();
                AudioManager.Instance.PlayPipeCompletedSound();
            }
        }
    }

    private void Update()
    {
        if (InputHandlerService.Current.GetClearAction())
        {
            pipeMeshRenderer.material = notCompletedMaterial;
            isCompleted = false;
        }
    }
}
