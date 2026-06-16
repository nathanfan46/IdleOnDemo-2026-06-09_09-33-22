using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(-100)]
public class PlayAreaController : MonoBehaviour
{
    public static PlayAreaController Instance { get; private set; }

    [SerializeField] RectTransform bottomDock;
    [SerializeField] float fallbackBottomInset = 0.22f;

    Camera cam;
    float depth;
    Vector2 halfExtents;
    float bottomInsetNormalized;

    public Vector2 HalfExtents => halfExtents;
    public float BottomInsetNormalized => bottomInsetNormalized;

    void Awake()
    {
        Instance = this;
        cam = GetComponent<Camera>();
        depth = -cam.transform.position.z;
        ResolveBottomDock();
    }

    void OnEnable()
    {
        if (Application.isPlaying)
            StartCoroutine(ApplyViewportWhenReady());
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void LateUpdate()
    {
        if (!Application.isPlaying) return;
        ResolveBottomDock();
        ApplyViewport();
        RefreshBounds();
    }

    IEnumerator ApplyViewportWhenReady()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        ResolveBottomDock();
        ApplyViewport();
        RefreshBounds();
    }

    void ResolveBottomDock()
    {
        if (bottomDock != null) return;
        var dock = GameObject.Find("BottomDock");
        if (dock != null)
            bottomDock = dock.GetComponent<RectTransform>();
    }

    void ApplyViewport()
    {
        if (cam == null) return;

        cam.enabled = true;

        if (!TryGetBottomInset(out bottomInsetNormalized))
        {
            cam.rect = new Rect(0f, 0f, 1f, 1f);
            return;
        }

        float height = Mathf.Clamp(1f - bottomInsetNormalized, 0.1f, 1f);
        if (float.IsNaN(bottomInsetNormalized) || float.IsNaN(height))
        {
            cam.rect = new Rect(0f, 0f, 1f, 1f);
            return;
        }

        cam.rect = new Rect(0f, bottomInsetNormalized, 1f, height);
    }

    bool TryGetBottomInset(out float inset)
    {
        inset = fallbackBottomInset;

        if (bottomDock == null)
            return true;

        if (Screen.height <= 0f)
            return false;

        Canvas.ForceUpdateCanvases();

        var corners = new Vector3[4];
        bottomDock.GetWorldCorners(corners);
        float dockHeight = corners[1].y - corners[0].y;
        if (dockHeight < 20f)
            return false;

        float dockTopY = corners[1].y;
        if (dockTopY <= 0f)
            return false;

        inset = Mathf.Clamp(dockTopY / Screen.height, 0.05f, 0.45f);
        return true;
    }

    void RefreshBounds()
    {
        if (cam == null) return;

        Vector3 bl = cam.ViewportToWorldPoint(new Vector3(0f, 0f, depth));
        Vector3 tr = cam.ViewportToWorldPoint(new Vector3(1f, 1f, depth));
        halfExtents = new Vector2(
            Mathf.Max(Mathf.Abs(bl.x), Mathf.Abs(tr.x)),
            Mathf.Max(Mathf.Abs(bl.y), Mathf.Abs(tr.y)));
    }

    public bool IsAboveBottomDock(Vector2 screenPos)
    {
        if (bottomDock == null) return true;

        var corners = new Vector3[4];
        bottomDock.GetWorldCorners(corners);
        return screenPos.y > corners[0].y + 1f;
    }

    public Vector3 ScreenToWorld(Vector2 screenPos)
    {
        Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
        world.z = 0f;
        return world;
    }

    public Vector3 Clamp(Vector3 worldPos, float padding)
    {
        worldPos.z = 0f;
        worldPos.x = Mathf.Clamp(worldPos.x, -halfExtents.x + padding, halfExtents.x - padding);
        worldPos.y = Mathf.Clamp(worldPos.y, -halfExtents.y + padding, halfExtents.y - padding);
        return worldPos;
    }

    public void GetWorldSize(out float width, out float height)
    {
        width = halfExtents.x * 2f;
        height = halfExtents.y * 2f;
    }
}
