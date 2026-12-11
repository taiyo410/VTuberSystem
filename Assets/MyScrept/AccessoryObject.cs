using UnityEngine;
using Live2D.Cubism.Core;
using System.Collections.Generic;

public class AccessoryObject : MonoBehaviour
{
    public AccessoryRotateHandle RotateHandle { get; private set; }                    //回転ハンドル
    private Camera mainCamera;
    private bool isDragging = false;
    private Vector3 offset;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;
    [SerializeField] private SpriteRenderer outLineRenderer;
    [SerializeField] private AccessoryRotateHandle rotateHandle;
    [SerializeField] private AccessoryFollow accessoryFollow;                     //アクセサリーのLive2Dモデル追従用スクリプト
    public AccessoryFollow AccessoryFollow { get; private set; }
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
        boxCollider = GetComponent<BoxCollider2D>();

        //RotateHandleの参照を設定
        RotateHandle = rotateHandle;

        // BoxCollider2DのサイズをSpriteRendererのサイズに合わせる
        //また、Awakeだと画像のロードがされてなく、サイズが(1,1)になるので
        //必ずStartで呼び出す
        boxCollider.size = spriteRenderer.bounds.size; 

        AccessoryFollow = accessoryFollow;
    }

    private void OnMouseDown()
    {
        isDragging = true;
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = transform.position.z; // Z座標を固定
        offset = transform.position - mousePosition;
    }

    public void CalculateDragOffset()
    {
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = transform.position.z; // Z座標を固定
        offset = transform.position - mousePosition;
    }

    public void SetSprite(Sprite sprite)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite;
            boxCollider.size = spriteRenderer.bounds.size; // BoxCollider2Dのサイズを更新
        }
    }

    public void DragAccessory()
    {
        if (isDragging)
        {
            Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = transform.position.z; // Z座標を固定
            transform.position = mousePosition + offset;
        }
    }

    private void OnDrawGizmos()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();

        if (col == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(
            col.bounds.center,
            col.bounds.size
        );
    }
    public void SetIsDrag(bool isDrag)
    {
        isDragging = isDrag;
    }

    public void SetScale(float scale)
    {
        transform.localScale = new Vector3(scale, scale, 1f);
    }
    public void SetIsActiveSelectedEditUI(bool isActive)
    {
        outLineRenderer.gameObject.SetActive(isActive);
        rotateHandle.gameObject.SetActive(isActive);
    }

    public void SetRotate(float angle)
    {
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
    public float GetScale()
    {
        //拡大率はxyz等しいのでとりあえずxを返す
        return transform.localScale.x; 
    }

}
