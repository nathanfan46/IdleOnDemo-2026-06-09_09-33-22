using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TextMeshProUGUI weaponSlotText;
    [SerializeField] TextMeshProUGUI armorSlotText;

    float holdTimer;
    bool holdTriggered;
    const float HOLD_DURATION = 0.5f;

    void Update()
    {
        if (GameManager.Instance.IsGamePaused)
        {
            if (Input.GetMouseButtonUp(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended))
                ResumeFromPanel();
            return;
        }

        bool inputDown = Input.GetMouseButton(0) || Input.touchCount > 0;
        if (inputDown)
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= HOLD_DURATION && !holdTriggered)
            {
                holdTriggered = true;
                OpenPanel();
            }
        }
        else
        {
            holdTimer = 0f;
            holdTriggered = false;
        }
    }

    void OpenPanel()
    {
        GameManager.Instance.PauseGame();
        panel.SetActive(true);
        RefreshPanel();
    }

    void ResumeFromPanel()
    {
        if (!panel.activeSelf) return;
        panel.SetActive(false);
        GameManager.Instance.ResumeGame();
    }

    void RefreshPanel()
    {
        string weapon = InventoryManager.Instance.GetEquipped("weapon");
        string armor = InventoryManager.Instance.GetEquipped("armor");
        weaponSlotText.text = string.IsNullOrEmpty(weapon) ? "Weapon: —" : "Weapon: " + weapon;
        armorSlotText.text = string.IsNullOrEmpty(armor) ? "Armor: —" : "Armor: " + armor;
    }
}
