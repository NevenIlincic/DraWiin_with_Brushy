using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrushColorPicker : MonoBehaviour
{
    [SerializeField] private Brush brush;
    [SerializeField] private Color currentColor = Color.red;
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float maxDistance = 1000f;

    private bool isHovered = false;

    private Material brushMat;
    private void Start()
    {
        brushMat = brush.GetBrushMaterial();
    }
    private void Update()
    {
        CheckIsHovered();
        if (isHovered && Input.GetMouseButtonDown(0)) {
            SetColor();
        }

    }
    public void SetColor()
    {
        if (brushMat != null)
            //brushMat.SetColor("_BrushColor", currentColor);
            brush.SetBrushColor(currentColor);
    }

    private void CheckIsHovered()
    {
        Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance) && hit.collider.gameObject == gameObject)
        {
            isHovered = true;
        }
        else
        {
            isHovered = false;
        }
    }
}
