using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    //[SerializeField] private GameObject ballsHolderGameObject;
    [SerializeField] private GameObject pipesHolderGameObject;
    private Pipe[] pipes;

    private int pipesCount;
    private int numCompletedPipes = 0;

    private void Start()
    {
        pipes = pipesHolderGameObject.GetComponentsInChildren<Pipe>();
        pipesCount = pipes.Length;
        foreach (Pipe singlePipe in pipes)
        {
            singlePipe.OnCompleted += OnPipeCompleted;
        }
        GameSettings.isPrimaryNavigation = true;
    }

    private void Update()
    {
        HandleInputs();
    }

    private void OnDestroy()
    {
        foreach (Pipe singlePipe in pipes)
        {
            singlePipe.OnCompleted -= OnPipeCompleted;
        }

    }

    private void OnPipeCompleted()
    {
        numCompletedPipes += 1;
        if (numCompletedPipes == pipesCount)
        {
            Debug.Log("LEVEL PREDJEN!");
        }
    }

    private void ResetCounter()
    {
        numCompletedPipes = 0;
    }

    private void HandleInputs()
    {
        if (InputHandlerService.Current.GetClearAction())
        {
            ResetCounter();
        }
    }
}
