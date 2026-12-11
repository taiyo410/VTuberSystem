using UnityEngine;

public class AccessoryRotateHandle : MonoBehaviour
{
    [SerializeField] private float worldScale=1f; // ワールドスケールを固定するためのスケール値
    [SerializeField] private SpriteRenderer targetRenderer; // 回転させるアクセサリーオブジェクト
    [SerializeField] private float distanceFromTarget = 0.5f; // アクセサリーオブジェクトからの距離
    private Camera mainCamera;
    private bool isDragging = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FollowTargetUpPos();
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        var p = transform.parent;
        if (p == null) { transform.localScale = Vector3.one * worldScale; return; }

        var ps = p.lossyScale;
        transform.localScale = new Vector3(
            worldScale / ps.x,
            worldScale / ps.y,
            worldScale / ps.z);

        FollowTargetUpPos();
    }


    private void OnMouseDown()
    {
        isDragging = true;
    }

    private void OnMouseDrag()
    {
        if (isDragging)
        {
            Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = targetRenderer.transform.position.z; // Z座標を固定
            CalculateRotate(mousePosition);
        }
    }
    private void OnMouseUp()
    {
        isDragging = false;
    }

    public void CalculateRotate(Vector3 mousePosition)
    {
        Vector3 direction = mousePosition - targetRenderer.transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        targetRenderer.transform.rotation = Quaternion.Euler(0, 0, angle - 90); // -90度しているのは、スプライトの向きが上向きであるため
    }


    public void FollowTargetUpPos()
    {
        float halfHeight = targetRenderer.sprite.bounds.size.y / 2f;
        float margin = distanceFromTarget / targetRenderer.transform.lossyScale.y; // ワールドで0.2離す

        transform.localPosition = new Vector3(0, halfHeight + margin, 0);
    }
}
