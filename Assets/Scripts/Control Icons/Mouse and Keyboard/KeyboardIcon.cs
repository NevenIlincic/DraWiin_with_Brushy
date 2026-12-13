using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KeyboardIcon : MonoBehaviour
{
    [Header("Icon")]
    [SerializeField] private Sprite buttonIconSprite;
    [SerializeField] private SpriteRenderer buttonIconSpriteRenderer;

    [Header("String Text")]
    [SerializeField] private string controlText;

    [Header("TextMeshPro")]
    [SerializeField] private TextMeshPro controlTextObject;


    private void Awake()
    {
        buttonIconSpriteRenderer.sprite = buttonIconSprite;
        controlTextObject.text = controlText;
    }
}
