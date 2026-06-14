using UnityEngine;

public class PortalController : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameResultUI.Instance != null && GameResultUI.Instance.IsGameEnded) return;

        int next = GameManager.Instance.CurrentUniverse + 1;
        if (next > 3)
        {
            GameResultUI.Instance?.ShowVictory();
            return;
        }

        SaveManager.Save(PlayerStats.Instance, InventoryManager.Instance, next, 0);
        GameManager.Instance.LoadUniverse(next);
    }
}
