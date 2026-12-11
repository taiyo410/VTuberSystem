using Live2D.Cubism.Core;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class AccessoryController : MonoBehaviour
{

    [SerializeField] private AccessoryManager accessoryManager;                     //アクセサリーの管理クラス
    [SerializeField] private UnityEngine.UI.Slider scaleSlider;                     //スケール調整用のスライダー 
    [SerializeField] private UnityEngine.UI.Button deleteButton;                    //削除ボタン
    private CubismDrawable cubismDrawable = null;                                   //Live2Dモデルの描画オブジェクト
    private int leftMouseButton = 0;                                                //左クリックのボタン番号

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        //アクセサリー編集UIを非表示にする
        SetIsActiveAccessoryEditUI(false);
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(leftMouseButton))
        {
            OnMouseDown();
        }

        if(Input.GetMouseButton(leftMouseButton))
        {
            OnMouseDrag();
        }

        if(Input.GetMouseButtonUp(leftMouseButton))
        {
            OnMouseUp();
        }
    }
    public void OnMouseDown()
    {
        //マウス座標を取り、そこに当たり判定のあるオブジェクトが存在するかを調べる
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hitCol = Physics2D.OverlapPoint(mousePosition);

        bool isHitAllUI=EventSystem.current.IsPointerOverGameObject();
        if (hitCol != null && hitCol.TryGetComponent<AccessoryObject>(out AccessoryObject hitAccessory))
        {
            SelectAccessory(hitAccessory);
            return;
        }
        //回転ハンドルまたはUI上のクリックなら選択状態を解除しない
        bool isHitRotateHandle = hitCol != null 
            && hitCol.GetComponent<AccessoryRotateHandle>() != null;
        bool isOverUI = EventSystem.current.IsPointerOverGameObject();
        if (isHitRotateHandle || isOverUI) return;

        //何もないところをクリックした場合は選択状態を解除する
        SetIsActiveAccessoryEditUI(false);
        accessoryManager.DeselectAccessory();
    }

    public void OnMouseDrag()
    {
        AccessoryObject selectedAccessory = accessoryManager.GetSelectedAccessory();
        if (selectedAccessory != null)
        {
            selectedAccessory.DragAccessory();
        }
    }
    public void OnMouseUp()
    {
        AccessoryObject selectedAccessory = accessoryManager.GetSelectedAccessory();
        if (selectedAccessory != null)
        {
            selectedAccessory.SetIsDrag(false);
            selectedAccessory.AccessoryFollow.TryGetRaycastHit(mainCamera, selectedAccessory.transform.position, out cubismDrawable);
            Debug.Log($"OnMouseUp: cubismDrawable={cubismDrawable?.name}");
        }
    }
    

    private void SelectAccessory(AccessoryObject hitAccessory)
    {
        SetIsActiveAccessoryEditUI(false);      //一旦UIを非表示にしてから、選択状態にすることでUIの更新を行う
        accessoryManager.SelectAccessory(hitAccessory);
        hitAccessory.CalculateDragOffset();
        hitAccessory.SetIsDrag(true);
        scaleSlider.SetValueWithoutNotify(hitAccessory.GetScale());
        SetIsActiveAccessoryEditUI(true);
    }

    public void SetAccessoryScale(float scale)
    {
        AccessoryObject selectedAccessory = accessoryManager.GetSelectedAccessory();
        if (selectedAccessory != null)
        {
            selectedAccessory.SetScale(scale);
        }

        //画像のサイズに応じて座標を追従させる
        selectedAccessory.RotateHandle.FollowTargetUpPos();
    }

    private void SetIsActiveAccessoryEditUI(bool isActive)
    {
        scaleSlider.gameObject.SetActive(isActive);
        deleteButton.gameObject.SetActive(isActive);

        AccessoryObject currentSelectAccessory= accessoryManager.GetSelectedAccessory();
        if (currentSelectAccessory != null)
        {
            currentSelectAccessory.SetIsActiveSelectedEditUI(isActive);
        }
    }

    public void OnDeleteButtonClicked()
    {
        if (accessoryManager != null)
        {
            accessoryManager.RemoveAccessory();
            SetIsActiveAccessoryEditUI(false);
        }
    }
}
