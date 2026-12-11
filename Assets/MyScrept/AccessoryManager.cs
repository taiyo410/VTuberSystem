using UnityEngine;
using System.Collections.Generic;
using NUnit.Framework;

public class AccessoryManager : MonoBehaviour
{
    //アクセサリー画像の配列
    private List<AccessoryObject> accessoryObjects = new List<AccessoryObject>();

    //アクセサリー画像の親オブジェクト
    [SerializeField] private GameObject accessoryPrefab;

    private AccessoryObject currentControlAccessory;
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

        AccessoryObject accessoryController = 
            newAccessory.GetComponent<AccessoryObject>();

        //SpriteRendererを取得
        SpriteRenderer spriteRenderer = newAccessory.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite;
        }

        //Listに追加
        accessoryObjects.Add(accessoryController);

        //現在選択中のアクセサリーがあれば、アウトラインを非表示にする
        if (currentControlAccessory != null)
        {
            currentControlAccessory.SetIsActiveSelectedEditUI(false);
        }

        //選択中のアクセサリーを更新
        currentControlAccessory = accessoryController;
    }

    public void SelectAccessory(AccessoryObject accessory)
    {
        if (accessoryObjects.Contains(accessory))
        {
            currentControlAccessory = accessory;
        }
    }

    public void DeselectAccessory()
    {
        if(currentControlAccessory!=null)
        {
            currentControlAccessory = null;
        }
    }
    public void RemoveAccessory()
    {
        if (accessoryObjects.Contains(currentControlAccessory))
        {
            accessoryObjects.Remove(currentControlAccessory);
            Destroy(currentControlAccessory.gameObject);
            currentControlAccessory = null;
        }
    }

    public AccessoryObject GetSelectedAccessory()
    {
        return currentControlAccessory;
    }
}