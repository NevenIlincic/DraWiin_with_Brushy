using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointersController : MonoBehaviour
{

    [SerializeField] private GameObject pointersGameObject;
    private void Start()
    {
        if (GameSettings.selectedInputMode == InputMode.MouseKeyboard)
        {
            pointersGameObject.SetActive(false);
        }
    }
}
