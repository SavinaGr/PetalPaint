using UnityEngine;
using UnityEngine.UI;

public class ColorPicker : MonoBehaviour
{
    [Header("Palette")]
    public Color[] palette = new Color[]
    {
        new Color(0.89f, 0.18f, 0.18f), // Red
        new Color(0.95f, 0.46f, 0.46f), // Salmon
        new Color(0.91f, 0.22f, 0.49f), // Crimson pink
        new Color(0.95f, 0.55f, 0.10f), // Orange
        new Color(0.98f, 0.78f, 0.15f), // Yellow
        new Color(0.85f, 0.90f, 0.22f), // Lime yellow
        new Color(0.22f, 0.72f, 0.35f), // Green
        new Color(0.11f, 0.62f, 0.62f), // Teal
        new Color(0.22f, 0.54f, 0.87f), // Blue
        new Color(0.49f, 0.47f, 0.87f), // Lavender
        new Color(0.58f, 0.18f, 0.80f), // Purple
        new Color(0.17f, 0.17f, 0.17f), // Near black
        new Color(0.50f, 0.50f, 0.50f), // Mid grey
        new Color(1.00f, 1.00f, 1.00f), // White
    };

    [Header("UI")]
    public Transform swatchContainer;   // Horizontal/Grid layout group
    public GameObject swatchPrefab;     // A prefab: Button + Image child
    public Image colorPreviewSwatch;    // Larger preview of active color

    [Header("Selection Style")]
    public Color selectedOutlineColor = Color.black;
    public float selectedOutlineWidth = 3f;

    private int _selectedIndex = 0;
    private Button[] _buttons;

    void Start()
    {
        _buttons = new Button[palette.Length];
        BuildPalette();
        SelectColor(0);
    }

    void BuildPalette()
    {
        // Clear any existing children (useful for hot reload in editor)
        foreach (Transform child in swatchContainer)
            Destroy(child.gameObject);

        for (int i = 0; i < palette.Length; i++)
        {
            int index = i; // capture for lambda

            GameObject go = Instantiate(swatchPrefab, swatchContainer);
            go.name = $"Swatch_{i}";

            // Set swatch colour
            Image img = go.GetComponentInChildren<Image>();
            img.color = palette[i];

            // Wire up button
            Button btn = go.GetComponent<Button>();
            btn.onClick.AddListener(() => SelectColor(index));
            _buttons[i] = btn;
        }
    }

    void SelectColor(int index)
    {
        // Remove highlight from previous
        if (_selectedIndex >= 0 && _selectedIndex < _buttons.Length)
            SetOutline(_buttons[_selectedIndex], false);

        _selectedIndex = index;

        // Highlight new selection
        SetOutline(_buttons[_selectedIndex], true);

        // Push color to painter
        Color c = palette[_selectedIndex];
        PaintManager.Instance.SetBrushColor(c);

        if (colorPreviewSwatch != null)
            colorPreviewSwatch.color = c;
    }

    void SetOutline(Button btn, bool active)
    {
        // Uses Unity's built-in Outline component on the swatch
        Outline outline = btn.GetComponent<Outline>();
        if (outline == null) return;

        outline.enabled = active;
        outline.effectColor = selectedOutlineColor;
        outline.effectDistance = new Vector2(selectedOutlineWidth, -selectedOutlineWidth);
    }

    // Call from external scripts if needed (e.g. reset button)
    public void ResetToFirstColor() => SelectColor(0);
}