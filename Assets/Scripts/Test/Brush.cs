using System.Reflection;
using UnityEngine;

public class Brush : MonoBehaviour
{
    [SerializeField] private RenderTexture canvasRT;
    [SerializeField] private Material brushMat;
    [SerializeField] private Color brushColor = Color.red;
    [SerializeField][Range(0.005f, 0.2f)] private float brushRadius = 0.03f;
    [SerializeField] private Camera targetCamera;
    [SerializeField] private GameObject canvasObject;
    private bool hasPrevUV;
    private Vector2 prevUV;

    [SerializeField] private float maxDistance = 100f;

    [SerializeField] private BrushIndicator indicator;

    [SerializeField] private float MaxPaintAmount = 25f;
    private float paintAmount;

    public void SetBrushColor(Color color)
    {
        paintAmount = MaxPaintAmount;
        brushColor = color;
    }
    public Material GetBrushMaterial()
    {
        return brushMat;
    }

    private void Awake()
    {
        paintAmount = MaxPaintAmount;
        if (targetCamera == null)
            targetCamera = Camera.main;
        ClearCanvas(Color.white);
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            ClearCanvas(Color.white);
            hasPrevUV = false;
            return;
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (brushRadius > 0.01f)
            {
                brushRadius -= 0.01f;
            }
        }
        if(Input.GetKeyDown(KeyCode.D))
        {
            if (brushRadius < 0.25f)
            {
                brushRadius += 0.01f;
            }
        }

        Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance) && hit.collider.gameObject == canvasObject)
        {
            Vector2 currentUV = hit.textureCoord;
            indicator.gameObject.SetActive(true);
            indicator.UpdateIndicator(hit, currentUV, brushRadius, canvasObject);
            if (!Input.GetMouseButton(0) || paintAmount <= 0f)
            {
                hasPrevUV = false;
                return;
            }
            if (currentUV.x < 0.01f || currentUV.x > 0.99f || currentUV.y < 0.01f || currentUV.y > 0.99f)
            {
                hasPrevUV = false;
                return;
            }
            paintAmount -= brushRadius;
            Debug.Log(paintAmount);
            if (!hasPrevUV)
            {
                StampAt(currentUV);
                prevUV = currentUV;
                hasPrevUV = true;
            }
            else
            {
                PaintLine(prevUV, currentUV);
                prevUV = currentUV;
            }
        }
        else
        {
            indicator.gameObject.SetActive(false);
            hasPrevUV = false;
        }
    }

    private void PaintLine(Vector2 fromUV, Vector2 toUV)
    {
        float dist = Vector2.Distance(fromUV, toUV);

        // Ako je skok prevelik (npr. preko ivice mesh-a), pocni novi stamp bez duge linije
        if (dist > 0.25f)
        {
            StampAt(toUV);
            return;
        }

        float stepSize = Mathf.Max(brushRadius * 0.25f, 0.001f);
        int steps = Mathf.CeilToInt(dist / stepSize);

        for (int i = 1; i <= steps; i++)
        {
            float t = (float)i / steps;
            StampAt(Vector2.Lerp(fromUV, toUV, t));
        }
    }

    private void StampAt(Vector2 uv)
    {
        brushMat.SetVector("_BrushUV", new Vector4(uv.x, uv.y, 0f, 0f));
        brushMat.SetFloat("_BrushRadius", brushRadius);
        brushMat.SetColor("_BrushColor", brushColor);

        RenderTexture temp = RenderTexture.GetTemporary(canvasRT.width, canvasRT.height, 0, canvasRT.format);
        Graphics.Blit(canvasRT, temp, brushMat);
        Graphics.Blit(temp, canvasRT);
        RenderTexture.ReleaseTemporary(temp);
    }

    public void ClearCanvas(Color clearColor)
    {
        if (canvasRT == null) return;

        RenderTexture prevActive = RenderTexture.active;
        RenderTexture.active = canvasRT;
        GL.Clear(true, true, clearColor);
        RenderTexture.active = prevActive;
    }

    //private void Update()
    //{
    //    if (targetCamera == null)
    //        return;


    //    if (Input.GetMouseButton(0))
    //    {
    //        PaintCanvas();
    //    }
    //}

    private void PaintCanvas()
    {
        Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
        Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.yellow);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            Debug.Log($"Pogodjen objekat: {hit.collider.gameObject.name}, tacka: {hit.point}, UV: {hit.textureCoord}");
        }
    }
}

