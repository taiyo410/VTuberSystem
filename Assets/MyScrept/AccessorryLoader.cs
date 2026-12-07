using UnityEngine;
using UnityEngine.UI;
using SFB;
using System.IO;

public class AccessorryLoader : MonoBehaviour
{
    AccessoryManager accessoryManager; // AccessoryManagerのインスタンスを保持する変数

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        accessoryManager = FindAnyObjectByType<AccessoryManager>(); // AccessoryManagerのインスタンスを取得
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenFile()
    {
        //ファイル選択ダイアログを開く
        string[] paths = StandaloneFileBrowser.OpenFilePanel("画像を選択"
                    , ""
                    , new[] { new ExtensionFilter("画像ファイル", "png", "jpg", "jpeg") }
                    , false);

        //キャンセルされた場合は何もしない
        if (paths.Length == 0||string.IsNullOrEmpty(paths[0]))
        {
            return;
        }

        //画像データを取得
        byte[] imageData = File.ReadAllBytes(paths[0]);

        //texture2Dに変換(生成テクスチャの幅と高さを仮指定)
        Texture2D texture = new Texture2D(2, 2);

        //画像データをテクスチャに読み込む
        if (!texture.LoadImage(imageData))
        {
            Destroy(texture);
            return;
        }

        //Spriteに変換
        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f));

        //UIに表示するためにManagerのImageコンポーネントに設定する
        accessoryManager.AddAccessoryImage(sprite);


    }
}
