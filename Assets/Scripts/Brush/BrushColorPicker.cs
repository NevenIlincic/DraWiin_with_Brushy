using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BrushColorPicker : MonoBehaviour
{
    [SerializeField] private Brush brush;
    [SerializeField] private Color currentColor = Color.red;
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float maxDistance = 1000f;
    [SerializeField] private float hoverScaleMultiplier = 1.25f;
    [SerializeField] private float lerpSpeed = 10f;

    private bool isHovered = false;

    private Material brushMat;

    private Vector3 initialScale;

    private void Awake()
    {
        initialScale = gameObject.transform.localScale;
    }
    private void Start()
    {
        brushMat = brush.GetBrushMaterial();
    }
    private void Update()
    {
        CheckIsHovered();
        if (isHovered && InputHandlerService.Current.GetConfirmButtonAction()) {
            SetColor();
        }
        UpdateScaleLerp();

    }
    public void SetColor()
    {
        if (brushMat != null)
            //brushMat.SetColor("_BrushColor", currentColor);
            brush.SetBrushColor(currentColor);
    }

    private void CheckIsHovered()
    {
        Ray ray = targetCamera.ScreenPointToRay(InputHandlerService.Current.GetPointerPosition());
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance) && hit.collider.gameObject == gameObject)
        {
            isHovered = true;
        }
        else
        {
            isHovered = false;
        }
    }
    private void UpdateScaleLerp()
    {
        Vector3 targetScale;
        if (isHovered)
        {
            targetScale = initialScale * hoverScaleMultiplier;
        }
        else
        {
            targetScale = initialScale;
        }
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            1f - Mathf.Exp(-lerpSpeed * Time.deltaTime)
        );
    }
}
