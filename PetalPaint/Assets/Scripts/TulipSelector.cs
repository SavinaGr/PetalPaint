using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TulipSelector : MonoBehaviour
{
    [Header("Tulip Models")]
    public GameObject[] tulips;            

    [Header("UI References")]
    public Button leftButton;
    public Button rightButton;
    public Button selectButton;
    public TextMeshProUGUI tulipNameLabel;

    [Header("Tulip Names")]
    public string[] tulipNames = new string[]
    {
        "Darwin Tulip",
        "Lily Flower Tulip",
        "Viridiflora Tulip"
    };

    [Header("Screens")]
    public GameObject selectionScreen;
    public GameObject paintScreen;

    [Header("Rotation")]
    public float rotationSpeed = 30f;

    private int _currentIndex = 0;
    private bool _isTransitioning = false;

    void Start()
    {
        leftButton.onClick.AddListener(OnLeftPressed);
        rightButton.onClick.AddListener(OnRightPressed);
        selectButton.onClick.AddListener(OnSelectPressed);

        RefreshDisplay();
    }

    void Update()
    {
        if (tulips[_currentIndex] != null)
        {
            tulips[_currentIndex].transform.Rotate(
                Vector3.up, rotationSpeed * Time.deltaTime, Space.World
            );
        }
    }

    void OnLeftPressed()
    {
        if (_isTransitioning) return;
        _currentIndex--;
        if (_currentIndex < 0)
            _currentIndex = tulips.Length - 1;
        RefreshDisplay();
    }

    void OnRightPressed()
    {
        if (_isTransitioning) return;
        _currentIndex++;
        if (_currentIndex >= tulips.Length)
            _currentIndex = 0;
        RefreshDisplay();
    }

    void RefreshDisplay()
    {
        for (int i = 0; i < tulips.Length; i++)
            tulips[i].SetActive(i == _currentIndex);

        if (tulipNameLabel != null && tulipNames.Length > _currentIndex)
            tulipNameLabel.text = tulipNames[_currentIndex];

        leftButton.interactable = _currentIndex > 0;
        rightButton.interactable = _currentIndex < tulips.Length - 1;
    }

    void OnSelectPressed()
    {
        PaintManager.Instance.SetTargetRenderer(
            tulips[_currentIndex].GetComponentInChildren<Renderer>()
        );

        selectionScreen.SetActive(false);
        paintScreen.SetActive(true);
    }

    public GameObject GetSelectedTulip() => tulips[_currentIndex];
}
