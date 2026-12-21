using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class BirdImageToggle : MonoBehaviour
{
    [Header("Image Settings")]
    [SerializeField] private Image targetImage;
    [SerializeField] private Sprite firstImage;
    [SerializeField] private Sprite secondImage;

    private bool showingSecondImage;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();

        if (targetImage == null)
        {
            targetImage = GetComponent<Image>();
        }
    }

    private void OnEnable()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        button.onClick.AddListener(ToggleImage);
    }

    private void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(ToggleImage);
        }
    }

    public void ToggleImage()
    {
        if (targetImage == null || firstImage == null || secondImage == null)
        {
            Debug.LogWarning("BirdImageToggle：請在 Inspector 指定 Target Image、First Image 和 Second Image。", this);
            return;
        }

        showingSecondImage = !showingSecondImage;
        targetImage.sprite = showingSecondImage ? secondImage : firstImage;
    }
}
