using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    private bool isLevelCompleted = false;
    //[SerializeField] private GameObject ballsHolderGameObject;
    [SerializeField] private GameObject pipesHolderGameObject;
    private Pipe[] pipes;
    private int pipesCount;
    private int numCompletedPipes = 0;

    [SerializeField] private int mainMenuSceneIndex = 0;

    [Header("Controllers")]
    [SerializeField] private CameraController cameraController;
    [SerializeField] private PauseMenuController pauseMenuController;

    private void Start()
    {
        pipes = pipesHolderGameObject.GetComponentsInChildren<Pipe>();
        pipesCount = pipes.Length;
        foreach (Pipe singlePipe in pipes)
        {
            singlePipe.OnCompleted += OnPipeCompleted;
        }
 
        GameSettings.isPrimaryNavigation = true;
        GameSettings.isGamePaused = false;
        Time.timeScale = 1.0f;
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

    public bool IsLevelCompleted()
    {
        return isLevelCompleted;
    }

    private void OnPipeCompleted()
    {
        numCompletedPipes += 1;
        if (numCompletedPipes == pipesCount)
        {
            isLevelCompleted = true;
            if (!cameraController.IsCanvasCameraMode())
            {
                StartCoroutine(OnCameraSwitchedToCanvasMode(0.5f));
            }
            else
            {
                pauseMenuController.ShowPauseMenu();
            }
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

    private IEnumerator OnCameraSwitchedToCanvasMode(float delay)
    {
        cameraController.SwitchToCanvasCamera();
        yield return new WaitForSecondsRealtime(delay);
        pauseMenuController.ShowPauseMenu();

    }
}
