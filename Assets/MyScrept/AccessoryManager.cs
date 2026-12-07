using UnityEngine;
using System.Collections.Generic;
using NUnit.Framework;

public class AccessoryManager : MonoBehaviour
{
    //アクセサリー画像の配列
    private List<Sprite> accessoryImages = new List<Sprite>();
    void Start()
    {
        
    }

    void LateUpdate()
    {
        
    }

    public void AddAccessoryImage(Sprite image)
    {
        accessoryImages.Add(image);
    }
}
