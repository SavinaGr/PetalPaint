using UnityEngine;
using UnityEngine.UI;

public class GameViewController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject paintModePanel;
    public GameObject previewModePanel;

    [Header("Buttons")]
    public Button doneButton;
    public Button editButton;
    public Button clearButton;

    [Header("Brush Size")]
    public Slider brushSizeSlider;

    void Start()
    {
        doneButton.onClick.AddListener(OnDone);
        editButton.onClick.AddListener(OnEdit);
        clearButton.onClick.AddListener(OnClear);

        brushSizeSlider.minValue = 5f;
        brushSizeSlider.maxValue = 80f;
        brushSizeSlider.value = PaintManager.Instance.brushSize;
        brushSizeSlider.onValueChanged.AddListener(v =>
            PaintManager.Instance.SetBrushSize(v));

        ShowPaintMode();
    }

    void OnDone()
    {
        ShowPreviewMode();
    }

    void OnEdit()
    {
        ShowPaintMode();
    }

    void OnClear()
    {
        PaintManager.Instance.ClearCanvas();
    }

    void ShowPaintMode()
    {
        paintModePanel.SetActive(true);
        previewModePanel.SetActive(false);
    }

    void ShowPreviewMode()
    {
        paintModePanel.SetActive(false);
        previewModePanel.SetActive(true);
    }
}