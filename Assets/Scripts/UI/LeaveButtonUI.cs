using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class LeaveButtonUI : MonoBehaviour
{
    Button button;
    Image baseImage;
    bool wired;

    void Awake() => Wire();

    void OnEnable() => Wire();

    void Wire()
    {
        if (wired) return;
        wired = true;

        button = GetComponent<Button>();
        baseImage = GetComponent<Image>();
        button.transition = Selectable.Transition.None;
        button.onClick.RemoveListener(OnClicked);
        button.onClick.AddListener(OnClicked);

        foreach (var label in GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            label.raycastTarget = false;
            label.alignment = TextAlignmentOptions.Center;
            if (string.IsNullOrWhiteSpace(label.text) || label.text.Contains("AUTO") || label.text.Contains("LEAVE"))
                label.text = "AFK";
        }
    }

    public void ApplyTheme(Sprite frameSprite)
    {
        Wire();

        if (frameSprite != null && baseImage != null)
        {
            baseImage.sprite = frameSprite;
            baseImage.type = Image.Type.Sliced;
            baseImage.preserveAspect = false;
            baseImage.raycastTarget = true;
        }

        if (button != null)
            button.targetGraphic = baseImage;
    }

    void OnClicked() => LeaveConfirmPopupUI.Show();

}
