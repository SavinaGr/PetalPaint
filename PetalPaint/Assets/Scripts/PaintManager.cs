using UnityEngine;
using UnityEngine.UI;

public class PaintManager : MonoBehaviour
{
    public class PaintManager : MonoBehaviour
    {
        [Header("Texture Settings")]
        public int textureWidth = 1024;
        public int textureHeight = 1024;
        public Color backgroundColor = Color.white;

        [Header("References")]
        public RawImage paintCanvas;
        public Renderer tulipRenderer;         

        [Header("Brush")]
        [Range(5f, 80f)] public float brushSize = 20f;
        public Color brushColor = Color.red;

        private RenderTexture _rt;
        private Texture2D _brushTex;

        public static PaintManager Instance { get; private set; }

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            InitTexture();
            RebuildBrush();
        }

        void InitTexture()
        {
            _rt = new RenderTexture(textureWidth, textureHeight, 0, RenderTextureFormat.ARGB32);
            _rt.enableRandomWrite = true;
            _rt.Create();

            ClearCanvas();

            paintCanvas.texture = _rt;
            tulipRenderer.material.SetTexture("_BaseMap", _rt);
        }

        public void ClearCanvas()
        {
            var prev = RenderTexture.active;
            RenderTexture.active = _rt;
            GL.Clear(false, true, backgroundColor);
            RenderTexture.active = prev;
        }

        public void PaintAtUV(Vector2 uv)
        {
            int px = Mathf.RoundToInt(uv.x * textureWidth);
            int py = Mathf.RoundToInt(uv.y * textureHeight);
            StampBrush(px, py);
        }

        void StampBrush(int cx, int cy)
        {
            var prev = RenderTexture.active;
            RenderTexture.active = _rt;

            GL.PushMatrix();
            GL.LoadPixelMatrix(0, textureWidth, 0, textureHeight);

            int half = Mathf.RoundToInt(brushSize / 2f);
            Graphics.DrawTexture(
                new Rect(cx - half, cy - half, brushSize, brushSize),
                _brushTex,
                new Rect(0, 0, 1, 1),
                0, 0, 0, 0,
                brushColor
            );

            GL.PopMatrix();
            RenderTexture.active = prev;
        }

        public void RebuildBrush()
        {
            int size = Mathf.Max(2, Mathf.RoundToInt(brushSize));
            _brushTex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            _brushTex.filterMode = FilterMode.Bilinear;

            Vector2 center = new Vector2(size / 2f, size / 2f);
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    float t = Mathf.Clamp01(1f - dist / (size / 2f));
                    float alpha = t * t;
                    _brushTex.SetPixel(x, y, new Color(1, 1, 1, alpha));
                }
            }
            _brushTex.Apply();
        }

        public void SetBrushColor(Color c) => brushColor = c;

        public void SetBrushSize(float s)
        {
            brushSize = s;
            RebuildBrush();
        }

        // Called by TulipSelector when the player confirms their choice
        public void SetTargetRenderer(Renderer selectedTulipRenderer)
        {
            tulipRenderer = selectedTulipRenderer;
            tulipRenderer.material.SetTexture("_BaseMap", _rt);
        }

        public RenderTexture GetTexture() => _rt;

        public Texture2D BakeTexture()
        {
            var snapshot = new Texture2D(textureWidth, textureHeight, TextureFormat.ARGB32, false);
            var prev = RenderTexture.active;
            RenderTexture.active = _rt;
            snapshot.ReadPixels(new Rect(0, 0, textureWidth, textureHeight), 0, 0);
            snapshot.Apply();
            RenderTexture.active = prev;
            return snapshot;
        }
    }
