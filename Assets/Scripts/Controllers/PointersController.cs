using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointersController : MonoBehaviour
{
    [SerializeField] private GameObject pointersGameObject;
    private void Update()
    {

        pointersGameObject.transform.position = InputHandlerService.Current.GetPointerPosition();

    }
    private void Awake()
    {
        DontDestroyOnLoad(pointersGameObject);
    }
    private void Start()
    {
        Cursor.visible = false;
        //if (GameSettings.selectedInputMode == InputMode.MouseKeyboard)
        //{
        //    pointersGameObject.SetActive(false);
        //}
    }
}
