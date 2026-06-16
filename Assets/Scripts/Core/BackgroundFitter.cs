using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[ExecuteAlways]
public class BackgroundFitter : MonoBehaviour
{
    [SerializeField] bool fitOnStart = true;
    [SerializeField] bool useTiled = true;
    [SerializeField] float padding = 0.25f;

    void Start()
    {
        if (fitOnStart && Application.isPlaying)
        {
            FitToCamera();
            StartCoroutine(RefitAfterPlayArea());
        }
    }

    System.Collections.IEnumerator RefitAfterPlayArea()
    {
        yield return null;
        FitToCamera();
    }

    void OnEnable()
    {
        if (fitOnStart)
            FitToCamera();
    }

    public void FitToCamera()
    {
        Camera cam = Camera.main;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (cam == null || !cam.orthographic || sr == null || sr.sprite == null)
            return;

        float worldHeight;
        float worldWidth;
        if (PlayAreaController.Instance != null)
        {
            PlayAreaController.Instance.GetWorldSize(out worldWidth, out worldHeight);
            worldWidth += padding;
            worldHeight += padding;
        }
        else
        {
            worldHeight = cam.orthographicSize * 2f + padding;
            worldWidth = worldHeight * cam.aspect + padding;
        }
        Vector3 camPos = cam.transform.position;

        if (useTiled)
        {
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(worldWidth, worldHeight);
            transform.localScale = Vector3.one;

            Vector2 pivotNorm = new Vector2(
                sr.sprite.pivot.x / sr.sprite.rect.width,
                sr.sprite.pivot.y / sr.sprite.rect.height);

            transform.position = new Vector3(
                camPos.x - worldWidth * 0.5f + worldWidth * pivotNorm.x,
                camPos.y - worldHeight * 0.5f + worldHeight * pivotNorm.y,
                0f);
        }
        else
        {
            sr.drawMode = SpriteDrawMode.Simple;
            Vector2 spriteSize = sr.sprite.bounds.size;
            float scale = Mathf.Max(worldWidth / spriteSize.x, worldHeight / spriteSize.y);
            transform.localScale = new Vector3(scale, scale, 1f);
            transform.position = new Vector3(camPos.x, camPos.y, 0f);
        }
    }
}
