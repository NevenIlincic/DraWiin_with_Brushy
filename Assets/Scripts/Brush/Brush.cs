using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

enum ActivatedLEDs
{
    Four,
    Three,
    Two,
    One,
    None
}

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
    private bool areLinesBuilt = false;

    private Vector3 lastPointerPosition;

    [SerializeField] private float maxDistance = 100f;

    [SerializeField] private BrushIndicator indicator;
    [SerializeField] private GameObject holderPlane;

    [SerializeField] private float MaxPaintAmount = 25f;
    private float paintAmount;

    [Header("3D Lines Settings")]
    [SerializeField] private KeyCode buildKey = KeyCode.Return;
    [SerializeField] private float strokeWidthScale = 1f;
    [SerializeField] private float minPointDistance = 0.02f;
    [SerializeField] private float depthPerStroke = 0.05f;
    [SerializeField] private Transform strokesParent;
    [SerializeField] private float behindDistance = 0.5f;

    [SerializeField] private float colorTolerance = 0.3f;

    [SerializeField] private float minRunLength = 0.02f;

    [Header("Colors")]
    [SerializeField] private Color brushColorRed = Color.red;
    [SerializeField] private Color brushColorBlue = Color.blue;
    [SerializeField] private Color brushColorYellow = Color.yellow;
    [SerializeField] private Color brushColorGreen = Color.green;
    [SerializeField] private Color planeColor = Color.gray;

    [Header("Controllers")]
    [SerializeField] private PauseMenuController pauseMenuController;

    [Header("Slider")]
    [SerializeField] private Slider paintAmountSliderIndicator;
    [SerializeField] private GameObject fillArea;

    // Wii LEDs
    private ActivatedLEDs activatedLeds = ActivatedLEDs.Four;

    private class Stroke
    {
        public List<Vector3> points = new List<Vector3>();
        public List<Vector2> uvs = new List<Vector2>();
        public Color color;
        public float width;
    }

    private Stroke currentStroke;
    private readonly List<Stroke> pendingStrokes = new List<Stroke>();
    private readonly List<GameObject> builtLines = new List<GameObject>();
    private int strokeCount;

    private string GetLayerFromColor(Color color)
    {
        string layerName = "layer_red";
        if (color == brushColorRed)
        {
            layerName = "layer_red";
        }
        else if (color == brushColorBlue)
        {
            layerName = "layer_blue";
        }
        else if (color == brushColorGreen)
        {
            layerName = "layer_green";
        }
        else if (color == brushColorYellow)
        {
            layerName = "layer_yellow";
        }
        return layerName;
    }

    private string GetLayerToIgnoreFromColor(Color color)
    {
        string layerToIgnore = "red_ball";
        if (color == brushColorRed)
        {
            layerToIgnore = "red_ball";
        }
        else if (color == brushColorBlue)
        {
            layerToIgnore = "blue_ball";
        }
        else if (color == brushColorGreen)
        {
            layerToIgnore = "green_ball";
        }
        else if (color == brushColorYellow)
        {
            layerToIgnore = "yellow_ball";
        }
        return layerToIgnore;
    }

    public void SetBrushColor(Color color)
    {
        FinishStroke();
        brushColor = color;
    }

    public Material GetBrushMaterial()
    {
        return brushMat;
    }

    private void Awake()
    {
        paintAmount = MaxPaintAmount;

        // Amount slider
        if (GameSettings.selectedInputMode == InputMode.WiiRemote)
        {
            paintAmountSliderIndicator.gameObject.SetActive(false);
        }
        paintAmountSliderIndicator.maxValue = MaxPaintAmount;
        paintAmountSliderIndicator.value = MaxPaintAmount;

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        ClearCanvas();
        InputManager.OnWiiRemoteConnected += OnWiiRemoteConnected;
    }

    private void OnDestroy()
    {
        InputManager.OnWiiRemoteConnected -= OnWiiRemoteConnected;
    }

    private void Start()
    {
        lastPointerPosition = InputHandlerService.Current.GetPointerPosition();
    }

    private void Update()
    {
        if (pauseMenuController.IsGamePaused())
        {
            return;
        }

        if (InputHandlerService.Current.GetClearAction())
        {
            if (paintAmount == MaxPaintAmount)
            {
                return;
            }

            areLinesBuilt = false;
            ClearCanvas();
            ClearAllStrokes();
            hasPrevUV = false;
            holderPlane.SetActive(true);
            paintAmount = MaxPaintAmount;
            paintAmountSliderIndicator.value = MaxPaintAmount;
            AudioManager.Instance.PlayClearCanvasSound();
            return;
        }
        if (InputHandlerService.Current.GetGenerate3DLinesAction())
        {
            areLinesBuilt = true;
            Build3DLines();
            AudioManager.Instance.PlayBuildLinesSound();
            return;
        }

        if (InputHandlerService.Current.GetStartAction())
        {
            if (areLinesBuilt)
            {
                hasPrevUV = false;
                holderPlane.SetActive(false);
            }
            return;
            //if (paintAmount == MaxPaintAmount)
            ////{
            ////    return;
            ////}

            ////if (!areLinesBuilt)
            ////{
            //areLinesBuilt = true;
            //    Build3DLines();
            //    AudioManager.Instance.PlayBuildLinesSound();
            ////}
            ////else
            ////{
            ////    hasPrevUV = false;
            ////    holderPlane.SetActive(false);
            ////}
        }

        if (InputHandlerService.Current.GetDecreaseBrushSizeAction())
        {
            if (brushRadius > 0.01f)
            {
                brushRadius -= 0.01f;
            }
        }

        if (InputHandlerService.Current.GetIncreaseBrushSizeAction())
        {
            if (brushRadius < 0.25f)
            {
                brushRadius += 0.01f;
            }
        }

        Ray ray = targetCamera.ScreenPointToRay(InputHandlerService.Current.GetPointerPosition());
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxDistance) && hit.collider.gameObject == canvasObject)
        {
            Vector2 currentUV = hit.textureCoord;
            indicator.gameObject.SetActive(true);
            indicator.UpdateIndicator(hit, currentUV, brushRadius, canvasObject);

            Vector3 pointerPosition = InputHandlerService.Current.GetPointerPosition();
            if (pointerPosition == lastPointerPosition)
            {
                return;
            }
            lastPointerPosition = pointerPosition;

            //if (areLinesBuilt)
            //{
            //    return;
            //}

            if (!InputHandlerService.Current.GetDrawAction() || paintAmount <= 0f)
            {
                FinishStroke();
                hasPrevUV = false;
                AudioManager.Instance.StopDrawingSound();
                return;
            }

            if (currentUV.x < 0.01f || currentUV.x > 0.99f || currentUV.y < 0.01f || currentUV.y > 0.99f)
            {
                FinishStroke();
                hasPrevUV = false;
                return;
            }

            float strokeCost = AddStrokePoint(hit.point - hit.normal * behindDistance, currentUV);

            float stampCost = 0f;
            if (!hasPrevUV)
            {
                StampAt(currentUV);
                prevUV = currentUV;
                hasPrevUV = true;
                stampCost = brushRadius * 0.25f;
            }
            else
            {
                PaintLine(prevUV, currentUV);
                prevUV = currentUV;
            }

            float totalSpent = strokeCost + stampCost;
            if (totalSpent > 0f)
            {
                paintAmount = Mathf.Max(0f, paintAmount - totalSpent);
                paintAmountSliderIndicator.value = paintAmount;

                AudioManager.Instance.PlayDrawingSound();
                if (GameSettings.selectedInputMode == InputMode.WiiRemote)
                {
                    CheckLedLights();
                }
                else
                {
                    CheckPaintAmountIndicator();
                }
            }
        }
        else
        {
            indicator.gameObject.SetActive(false);
            FinishStroke();
            hasPrevUV = false;
        }
    }

    private float AddStrokePoint(Vector3 worldPoint, Vector2 uv)
    {
        if (currentStroke == null)
        {
            currentStroke = new Stroke();
            currentStroke.color = brushColor;
            currentStroke.width = brushRadius * 2f * canvasObject.transform.lossyScale.x * 10f * strokeWidthScale;
        }

        int last = currentStroke.points.Count - 1;
        if (last < 0)
        {
            currentStroke.points.Add(worldPoint);
            currentStroke.uvs.Add(uv);
            return 0f;
        }

        float segmentDistance = Vector3.Distance(currentStroke.points[last], worldPoint);
        if (segmentDistance >= minPointDistance)
        {
            currentStroke.points.Add(worldPoint);
            currentStroke.uvs.Add(uv);
            return segmentDistance * brushRadius;
        }

        return 0f;
    }

    private void FinishStroke()
    {
        if (currentStroke != null && currentStroke.points.Count >= 2)
        {
            pendingStrokes.Add(currentStroke);
            strokeCount++;
        }
        currentStroke = null;
    }

    // BUILDING 3D LINES BASED ON CANVAS

    public void Build3DLines()
    {
        FinishStroke();
        if (pendingStrokes.Count == 0)
        {
            return;
        }

        DestroyBuiltLines();

        Texture2D tex = ReadCanvas();
        float uvStep = 1f / Mathf.Max(tex.width, tex.height);
        int index = 0;

        foreach (Stroke s in pendingStrokes)
        {
            List<Vector3> run = new List<Vector3>();

            for (int i = 0; i < s.points.Count; i++)
            {
                if (i == 0)
                {
                    TrySample(tex, s, s.points[0], s.uvs[0], run, ref index);
                    continue;
                }

                Vector3 wA = s.points[i - 1];
                Vector3 wB = s.points[i];
                Vector2 uA = s.uvs[i - 1];
                Vector2 uB = s.uvs[i];
                float uvDist = Vector2.Distance(uA, uB);

                if (uvDist > 0.25f)
                {
                    FlushRun(run, s, ref index);
                    TrySample(tex, s, wB, uB, run, ref index);
                    continue;
                }

                int steps = Mathf.Max(1, Mathf.CeilToInt(uvDist / uvStep));
                for (int k = 1; k <= steps; k++)
                {
                    float t = (float)k / steps;
                    TrySample(tex, s, Vector3.Lerp(wA, wB, t), Vector2.Lerp(uA, uB, t), run, ref index);
                }
            }
            FlushRun(run, s, ref index);
        }

        Destroy(tex);
        //pendingStrokes.Clear();
        strokeCount = 0;
    }

    private void TrySample(Texture2D tex, Stroke s, Vector3 world, Vector2 uv, List<Vector3> run, ref int index)
    {
        Color pixel = tex.GetPixelBilinear(uv.x, uv.y);
        if (ColorDistance(pixel, s.color) <= colorTolerance)
        {
            run.Add(world);
        }
        else
        {
            FlushRun(run, s, ref index);
        }
    }

    private void FlushRun(List<Vector3> run, Stroke s, ref int index)
    {
        if (run.Count >= 2)
        {
            float length = 0f;
            for (int i = 1; i < run.Count; i++)
            {
                length += Vector3.Distance(run[i - 1], run[i]);
            }

            if (length >= minRunLength)
            {
                Create3DLine(run, s.color, s.width, index);
                index++;
            }
        }
        run.Clear();
    }

    private static float ColorDistance(Color a, Color b)
    {
        return new Vector3(a.r - b.r, a.g - b.g, a.b - b.b).magnitude;
    }

    private Texture2D ReadCanvas()
    {
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = canvasRT;

        Texture2D tex = new Texture2D(canvasRT.width, canvasRT.height, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, canvasRT.width, canvasRT.height), 0, 0);
        tex.Apply();

        RenderTexture.active = prev;
        return tex;
    }

    private void Create3DLine(List<Vector3> points, Color color, float width, int index)
    {
        GameObject go = new GameObject("Stroke3D_" + index);
        go.layer = LayerMask.NameToLayer(GetLayerFromColor(color));
        if (strokesParent != null)
        {
            go.transform.SetParent(strokesParent, true);
        }

        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.positionCount = points.Count;
        lr.SetPositions(points.ToArray());

        lr.startWidth = width;
        lr.endWidth = width;
        lr.numCapVertices = 6;
        lr.numCornerVertices = 6;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = color;
        lr.endColor = color;

        lr.Simplify(0.005f);

        AddColliders(go, lr, width * 0.5f, color);
        builtLines.Add(go);
    }

    private void AddColliders(GameObject parent, LineRenderer lr, float radius, Color color)
    {
        Vector3[] pts = new Vector3[lr.positionCount];
        lr.GetPositions(pts);

        for (int i = 0; i < pts.Length - 1; i++)
        {
            Vector3 a = pts[i];
            Vector3 b = pts[i + 1];
            Vector3 dir = b - a;
            float len = dir.magnitude;
            if (len < 0.0001f)
            {
                continue;
            }

            GameObject seg = new GameObject("Seg_" + i);
            seg.layer = parent.layer;
            seg.transform.SetParent(parent.transform, true);
            seg.transform.position = (a + b) * 0.5f;
            seg.transform.rotation = Quaternion.LookRotation(dir);

            CapsuleCollider cap = seg.AddComponent<CapsuleCollider>();
            cap.excludeLayers = LayerMask.GetMask(GetLayerToIgnoreFromColor(color));
            cap.direction = 2;
            cap.radius = radius;
            cap.height = len + radius * 2f;
        }
    }

    private void DestroyBuiltLines()
    {
        foreach (GameObject go in builtLines)
        {
            if (go != null)
            {
                Destroy(go);
            }
        }
        builtLines.Clear();
    }

    private void ClearAllStrokes()
    {
        currentStroke = null;
        pendingStrokes.Clear();
        strokeCount = 0;
        DestroyBuiltLines();
    }

    // DRAWING ON CANVAS

    private void PaintLine(Vector2 fromUV, Vector2 toUV)
    {
        float dist = Vector2.Distance(fromUV, toUV);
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

    public void ClearCanvas()
    {
        if (canvasRT == null)
        {
            return;
        }
        pendingStrokes.Clear();
        fillArea.gameObject.SetActive(true);

        RenderTexture prevActive = RenderTexture.active;
        RenderTexture.active = canvasRT;
        GL.Clear(true, true, planeColor);
        RenderTexture.active = prevActive;

        if (GameSettings.selectedInputMode == InputMode.WiiRemote && InputManager.wiimote != null)
        {
            activatedLeds = ActivatedLEDs.Four;
            InputManager.wiimote.SendPlayerLED(true, true, true, true);
        }
    }

    private void OnWiiRemoteConnected()
    {
        activatedLeds = ActivatedLEDs.Four;
        InputManager.wiimote.SendPlayerLED(true, true, true, true);
    }

    // PAINT AMOUNT

    private void CheckLedLights()
    {
        int brushPercentage = Mathf.RoundToInt((paintAmount / MaxPaintAmount) * 100f);

        ActivatedLEDs targetLEDs;
        if (brushPercentage > 75)
        {
            targetLEDs = ActivatedLEDs.Four;
        }
        else if (brushPercentage > 50)
        {
            targetLEDs = ActivatedLEDs.Three;
        }
        else if (brushPercentage > 25)
        {
            targetLEDs = ActivatedLEDs.Two;
        }
        else if (brushPercentage > 0)
        {
            targetLEDs = ActivatedLEDs.One;
        }
        else
        {
            targetLEDs = ActivatedLEDs.None;
        }

        if (targetLEDs == activatedLeds)
        {
            return;
        }
        activatedLeds = targetLEDs;

        switch (activatedLeds)
        {
            case ActivatedLEDs.Four:
                InputManager.wiimote.SendPlayerLED(true, true, true, true);
                break;
            case ActivatedLEDs.Three:
                InputManager.wiimote.SendPlayerLED(true, true, true, false);
                break;
            case ActivatedLEDs.Two:
                InputManager.wiimote.SendPlayerLED(true, true, false, false);
                break;
            case ActivatedLEDs.One:
                InputManager.wiimote.SendPlayerLED(true, false, false, false);
                break;
            case ActivatedLEDs.None:
                InputManager.wiimote.SendPlayerLED(false, false, false, false);
                if (InputManager.inputs != null)
                {
                    InputManager.inputs.RumbleWiimoteForSeconds(0.5f);
                }
                break;
        }
    }

    private void CheckPaintAmountIndicator()
    {
        if (paintAmount <= 0)
        {
            if (fillArea.activeSelf)
            {
                fillArea.gameObject.SetActive(false);
            }
        }
        else
        {
            if (!fillArea.activeSelf)
            {
                fillArea.gameObject.SetActive(true);
            }
        }
    }
}