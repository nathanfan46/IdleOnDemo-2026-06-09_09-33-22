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
            continueButton.gameObject.SetActive(SaveManager.HasSave());
    }

    public void OnNewGame()
    {
        SaveManager.ClearSave();
        InventoryManager.DestroyIfExists(immediate: true);
        GameManager.Instance.LoadUniverseFromMenu(1);
    }

    public void OnContinue()
    {
        if (!SaveManager.HasSave())
        {
            Debug.LogWarning("Continue: no save data found. Reach a portal or quit from a universe to save progress.");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("Continue: GameManager is missing.");
            return;
        }

        if (SaveManager.HasPendingAfkReturn())
            GameManager.Instance.LoadAfkReturn();
        else
            GameManager.Instance.LoadUniverseFromMenu(SaveManager.GetSavedUniverse(), loadSave: true);
    }
}
