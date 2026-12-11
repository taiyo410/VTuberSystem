using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.Raycasting;
using UnityEngine;

public class AccessoryFollow : MonoBehaviour
{
    private CubismRaycaster raycaster;
    private readonly CubismRaycastHit[] results = new CubismRaycastHit[1];

    private void Start()
    {
        raycaster = FindAnyObjectByType<CubismRaycaster>();
        if (raycaster == null)
        {
            Debug.LogError("CubismRaycaster not found in the scene.");
        }
    }

    public bool TryGetRaycastHit(Camera mainCamera, Vector2 accessoryWorldPos,out CubismDrawable drawable)
    {
        Vector3 screenPos=mainCamera.WorldToScreenPoint(accessoryWorldPos);
        Ray ray=mainCamera.ScreenPointToRay(screenPos);

        int count = raycaster.Raycast(ray, results);
        if (count > 0)
        {
            drawable = results[0].Drawable;
            return true;
        }
        drawable = null;
        return false;
    }
}
