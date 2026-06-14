using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] Button continueButton;

    void Start()
    {
        if (continueButton != null)
            continueButton.interactable = SaveManager.HasSave();
    }

    public void OnNewGame()
    {
        SaveManager.ClearSave();
        PersistentHUD.DestroyIfExists();
        PersistentPlayer.DestroyIfExists();
        GameManager.Instance.LoadUniverse(1);
    }

    public void OnContinue()
    {
        if (!SaveManager.HasSave()) return;
        GameManager.Instance.LoadUniverseFromSave(SaveManager.GetSavedUniverse());
    }
}
