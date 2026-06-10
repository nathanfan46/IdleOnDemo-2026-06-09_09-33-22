using UnityEngine;

public class GamerController : MonoBehaviour
{
    [SerializeField] float boundaryPadding = 0.5f;

    Camera mainCam;
    Vector3 screenBounds;

    void Start()
    {
        mainCam = Camera.main;
        screenBounds = mainCam.ScreenToWorldPoint(
            new Vector3(Screen.width, Screen.height, mainCam.transform.position.z));
    }

    void Update()
    {
        if (GameManager.Instance.IsGamePaused) return;
        HandleDragInput();
    }

    void HandleDragInput()
    {
        Vector2 inputPos = Vector2.zero;
        bool inputActive = false;

        if (Input.touchCount > 0)
        {
            inputPos = Input.GetTouch(0).position;
            inputActive = true;
        }
        else if (Input.GetMouseButton(0))
        {
            inputPos = Input.mousePosition;
            inputActive = true;
        }

        if (!inputActive) return;

        Vector3 worldPos = mainCam.ScreenToWorldPoint(
            new Vector3(inputPos.x, inputPos.y, -mainCam.transform.position.z));
        worldPos.z = 0f;

        worldPos.x = Mathf.Clamp(worldPos.x, -screenBounds.x + boundaryPadding, screenBounds.x - boundaryPadding);
        worldPos.y = Mathf.Clamp(worldPos.y, -screenBounds.y + boundaryPadding, screenBounds.y - boundaryPadding);

        transform.position = worldPos;
    }

    public void MoveTo(Vector3 target, float speed)
    {
        if (GameManager.Instance.IsGamePaused) return;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }
}
