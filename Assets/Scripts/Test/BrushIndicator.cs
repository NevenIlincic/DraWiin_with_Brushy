using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrushIndicator : MonoBehaviour
{
    [SerializeField] private LineRenderer brushIndicator;
    [SerializeField] private int indicatorSegments = 64;
    [SerializeField] private float surfaceOffset = 0.005f;

    public void UpdateIndicator(RaycastHit hit, Vector2 uv, float brushRadius, GameObject canvasObject)
    {
        if (brushIndicator == null) return;

        brushIndicator.gameObject.SetActive(true);
        brushIndicator.positionCount = indicatorSegments;

        float canvasWidthWorld = 10f * canvasObject.transform.lossyScale.x;
        float worldRadius = brushRadius * canvasWidthWorld;

        Vector3 center = hit.point + hit.normal * surfaceOffset;
        Vector3 tangent = Vector3.Cross(hit.normal, Vector3.forward);
        if (tangent.sqrMagnitude < 0.001f)
            tangent = Vector3.Cross(hit.normal, Vector3.right);
        tangent.Normalize();
        Vector3 bitangent = Vector3.Cross(hit.normal, tangent).normalized;

        for (int i = 0; i < indicatorSegments; i++)
        {
            float angle = (float)i / indicatorSegments * Mathf.PI * 2f;
            Vector3 offset = (tangent * Mathf.Cos(angle) + bitangent * Mathf.Sin(angle)) * worldRadius;
            brushIndicator.SetPosition(i, center + offset);
        }
    }
}
