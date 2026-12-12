using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class HudButton : MonoBehaviour
{

    [SerializeField] private Camera targetCamera;
    [SerializeField] private float maxDistance = 1000f;

    private bool isHovered = false;
    private Vector3 initialScale;
    [SerializeField] private float hoverScaleMultiplier = 1.25f;
    [SerializeField] private float lerpSpeed = 10f;


    [Header("Background Sprite")]
    [SerializeField] protected GameObject enabledBackgroundGameObject;
    [SerializeField] protected GameObject disabledBackgroundGameObject;

    private Animator backgroundAnimator;

    protected BoxCollider boxCollider;
    protected virtual void Awake()
    {
        initialScale = transform.localScale;
        boxCollider = GetComponent<BoxCollider>();
        backgroundAnimator = enabledBackgroundGameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        CheckIsHovered();
        UpdateScaleLerp();
        if (InputHandlerService.Current.GetConfirmButtonAction() && isHovered)
        {
            Interact();
        }
    }

    private void CheckIsHovered()
    {
        Ray ray = targetCamera.ScreenPointToRay(InputHandlerService.Current.GetPointerPosition());
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance) && hit.collider.gameObject == gameObject)
        {
            if (!isHovered)
            {
                isHovered = true;
                backgroundAnimator.SetTrigger("PlayAnimation");
            }
        }
        else
        {
            if(isHovered)
            {
                isHovered = false;
                backgroundAnimator.SetTrigger("StopAnimation");
            }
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

    protected abstract void Interact();
}
