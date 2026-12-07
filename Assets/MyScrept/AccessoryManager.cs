using UnityEngine;
using System.Collections.Generic;
using NUnit.Framework;

public class AccessoryManager : MonoBehaviour
{
    //アクセサリー画像の配列
    private List<GameObject> accessoryImages = new List<GameObject>();

    //アクセサリー画像の親オブジェクト
    [SerializeField] private GameObject accessoryPrefab;
    void Start()
    {
        
    }

    void LateUpdate()
    {
        
    }

    public void AddAccessoryImage(Sprite sprite)
    {
        if (sprite == null) return;

        //Prefabから新しいアクセサリー画像を生成
        GameObject newAccessory = Instantiate(accessoryPrefab);

        //SpriteRendererを取得
        SpriteRenderer spriteRenderer = newAccessory.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite;
        }

        //Listに追加
        accessoryImages.Add(newAccessory);
    }
}
