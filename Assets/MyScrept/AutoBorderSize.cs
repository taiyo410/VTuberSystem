using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AutoBorderSize : MonoBehaviour
{
    public SpriteRenderer targetRenderer;
    public float thickness = 0.1f; // 枠の太さを指定する変数
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpriteRenderer border = GetComponent<SpriteRenderer>();
        border.drawMode=SpriteDrawMode.Sliced;

        Vector2 size = targetRenderer.sprite.bounds.size;
        border.size = size + Vector2.one * thickness * 2;

        //枠の位置をスプライトの中心に合わせる
        transform.localPosition = targetRenderer.sprite.bounds.center;
    }
}
