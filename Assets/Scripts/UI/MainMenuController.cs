using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] Button continueButton;

    void Awake()
    {
        var persistentHud = GetComponent<PersistentHUD>();
        if (persistentHud != null)
            Destroy(persistentHud);
    }

    void Start()
    {
        if (continueButton != null)
            continueButton.interactable = SaveManager.HasSave();
    }

    public void OnNewGame()
    {
        SaveManager.ClearSave();
        InventoryManager.DestroyIfExists(immediate: true);
        GameManager.Instance.LoadUniverseFromMenu(1);
    }

    public void OnContinue()
    {
        if (!SaveManager.HasSave()) return;
        GameManager.Instance.LoadUniverseFromMenu(SaveManager.GetSavedUniverse(), loadSave: true);
    }
}
