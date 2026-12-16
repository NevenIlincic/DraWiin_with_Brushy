using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum HudButtonType
{
    Resume,
    Exit,
    ChangeInputMode,
    WiiRemoteINputMode,
    MouseKeyboardInputMode,
    Back,
    Start,
    Controls,
    LevelSelection,
    Level,
    NextLevel
}


public abstract class HudButton : MonoBehaviour
{
    public event Action<HudButtonType> OnButtonPressed;
    public event Action<int> OnButtonHovered;
    private void TriggerOnButtonPressed(HudButtonType type) => OnButtonPressed?.Invoke(type);
    private void TriggerOnButtonHovered(int index) => OnButtonHovered?.Invoke(index);

    [SerializeField] private Camera targetCamera;
    [SerializeField] private float maxDistance = 1000f;

    private bool isHovered = false;
    private bool isSelected = false;
    private Vector3 initialScale;
    [SerializeField] private float hoverScaleMultiplier = 1.25f;
    [SerializeField] private float lerpSpeed = 10f;


    [Header("Background Sprite")]
    [SerializeField] protected GameObject enabledBackgroundGameObject;
    [SerializeField] protected GameObject disabledBackgroundGameObject;

    [SerializeField] protected HudButtonType buttonType = HudButtonType.Resume;

    [SerializeField] private int buttonIndex = 0;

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
        if (GameSettings.isPrimaryNavigation)
        {
            CheckIsHovered();
        }
        UpdateScaleLerp();
        HandleInputs();
    }

    private void CheckIsHovered()
    {
        Ray ray = targetCamera.ScreenPointToRay(InputHandlerService.Current.GetPointerPosition());
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance) && hit.collider.gameObject == gameObject)
        {
            if (!isHovered)
            {
                isHovered = true;
                //backgroundAnimator.SetTrigger("PlayAnimation");
                TriggerOnButtonHovered(buttonIndex);
            }
        }
        else
        {
            if(isHovered)
            {
                isHovered = false;
                //backgroundAnimator.SetTrigger("StopAnimation");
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
            1f - Mathf.Exp(-lerpSpeed * Time.unscaledDeltaTime)
        );
    }

    protected virtual void Interact()
    {
        TriggerOnButtonPressed(buttonType);
    }

    private void HandleInputs()
    {
        if (InputHandlerService.Current.GetConfirmButtonAction() && isHovered)
        {
            Interact();
        }
    }

    public void SetIsHovered(bool hovered)
    {
        isHovered = hovered;
        //if (isHovered)
        //{
        //    backgroundAnimator.SetTrigger("PlayAnimation");
        //}
        //else
        //{
        //    backgroundAnimator.SetTrigger("StopAnimation");
        //}
    }

}
