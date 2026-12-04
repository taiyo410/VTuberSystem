using UnityEditor;
using UnityEngine;


[CustomPropertyDrawer(typeof(MotionData))]
public class MotionControllerDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        // 各プロパティの取得
        var animationClip = property.FindPropertyRelative("animationClip");
        var isExtend = property.FindPropertyRelative("isExtend");
        // デフォルトの座標を取得
        float height = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;
        position.height = height;
        // AnimationClipの表示
        EditorGUI.PropertyField(position, animationClip);
        position.y += height + spacing;
        // isExtend配列の表示
        for (int i = 0; i < isExtend.arraySize; i++)
        {
            var element = isExtend.GetArrayElementAtIndex(i);
            string fingerType = ((FingerType)i).ToString();
        EditorGUI.PropertyField(position, element, new GUIContent(fingerType.ToString()));
            position.y += (height + spacing);
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var isExtend = property.FindPropertyRelative("isExtend");
        return (EditorGUIUtility.singleLineHeight +
                EditorGUIUtility.standardVerticalSpacing) * (isExtend.arraySize + 1);
    }
}