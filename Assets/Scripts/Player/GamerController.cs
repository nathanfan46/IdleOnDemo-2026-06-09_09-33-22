using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GamerController : MonoBehaviour
{
    [SerializeField] float boundaryPadding = 0.5f;
    [Header("Direction sprites (optional)")]
    [SerializeField] Sprite spriteUp;
    [SerializeField] Sprite spriteDown;
    [SerializeField] Sprite spriteLeft;
    [SerializeField] Sprite spriteRight;

    Camera mainCam;
    Vector2 screenBounds;
    Collider2D bodyCollider;
    SpriteRenderer spriteRenderer;
    bool isDragging;
    Vector3 lastPosition;
    bool hasDirectionSprites;

    void Awake()
    {
        bodyCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        hasDirectionSprites = spriteUp != null && spriteDown != null && spriteLeft != null && spriteRight != null;
    }

    void Start()
    {
        mainCam = Camera.main;
        RefreshScreenBounds();
        lastPosition = transform.position;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGamePaused) return;
        RefreshScreenBounds();
        if (AutoController.Instance != null && AutoController.Instance.IsAutoOn) return;
        HandleDragInput();
    }

    void LateUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGamePaused) return;
        UpdateFacingFromMovement();
        lastPosition = transform.position;
    }

    void UpdateFacingFromMovement()
    {
        if (!hasDirectionSprites || spriteRenderer == null) return;

        Vector2 delta = (Vector2)(transform.position - lastPosition);
        if (delta.sqrMagnitude < 0.00001f) return;

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            spriteRenderer.sprite = delta.x > 0f ? spriteRight : spriteLeft;
        else
            spriteRenderer.sprite = delta.y > 0f ? spriteUp : spriteDown;
    }

    void RefreshScreenBounds()
    {
        if (PlayAreaController.Instance != null)
        {
            screenBounds = PlayAreaController.Instance.HalfExtents;
            return;
        }

        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;
        Vector3 max = mainCam.ScreenToWorldPoint(
            new Vector3(Screen.width, Screen.height, mainCam.transform.position.z));
        screenBounds = new Vector2(Mathf.Abs(max.x), Mathf.Abs(max.y));
    }

    void HandleDragInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!IsPointerInPlayArea(Input.mousePosition)) return;
            if (IsPointerOverBlockingUI(Input.mousePosition)) return;
            isDragging = IsPointerOnPlayer(Input.mousePosition);
        }
        if (Input.GetMouseButtonUp(0))
            isDragging = false;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                if (!IsPointerInPlayArea(touch.position)) return;
                if (IsPointerOverBlockingUI(touch.position, touch.fingerId)) return;
                isDragging = IsPointerOnPlayer(touch.position);
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                isDragging = false;
        }

        if (!isDragging) return;

        Vector2 inputPos = Input.touchCount > 0 ? Input.GetTouch(0).position : Input.mousePosition;
        transform.position = ClampToPlayArea(ScreenToWorld(inputPos));
    }

    bool IsPointerOverBlockingUI(Vector2 screenPos, int pointerId = -1)
    {
        if (EventSystem.current == null) return false;

        var data = new PointerEventData(EventSystem.current) { position = screenPos };
        if (pointerId >= 0)
            data.pointerId = pointerId;

        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);
        foreach (var hit in results)
        {
            if (hit.gameObject.GetComponent<Button>() != null) return true;
            if (hit.gameObject.GetComponent<Slider>() != null) return true;
            if (hit.gameObject.GetComponent<Scrollbar>() != null) return true;
        }
        return false;
    }

    bool IsPointerOnPlayer(Vector2 screenPos)
    {
        Vector2 world = ScreenToWorld(screenPos);
        if (spriteRenderer != null)
            return spriteRenderer.bounds.Contains(world);
        return bodyCollider != null && bodyCollider.OverlapPoint(world);
    }

    bool IsPointerInPlayArea(Vector2 screenPos)
    {
        if (PlayAreaController.Instance != null)
            return PlayAreaController.Instance.IsAboveBottomDock(screenPos);
        return true;
    }

    Vector3 ScreenToWorld(Vector2 screenPos)
    {
        if (PlayAreaController.Instance != null)
            return PlayAreaController.Instance.ScreenToWorld(screenPos);

        if (mainCam == null) mainCam = Camera.main;
        Vector3 world = mainCam.ScreenToWorldPoint(
            new Vector3(screenPos.x, screenPos.y, -mainCam.transform.position.z));
        world.z = 0f;
        return world;
    }

    public void MoveTo(Vector3 target, float speed)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGamePaused) return;
        transform.position = ClampToPlayArea(
            Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime));
    }

    public Vector3 ClampToPlayArea(Vector3 worldPos)
    {
        worldPos.z = 0f;
        worldPos.x = Mathf.Clamp(worldPos.x, -screenBounds.x + boundaryPadding, screenBounds.x - boundaryPadding);
        worldPos.y = Mathf.Clamp(worldPos.y, -screenBounds.y + boundaryPadding, screenBounds.y - boundaryPadding);
        return worldPos;
    }
}
