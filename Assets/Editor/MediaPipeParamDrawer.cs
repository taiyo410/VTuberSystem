using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(FaceParameterMapping))]
public class MediaPipeParamDrawer: PropertyDrawer
{
    private int selectedIndex = 4;
    public override void OnGUI(Rect position,SerializedProperty property, GUIContent label)
    {
        //inspectorの設定を始める
        EditorGUI.BeginProperty(position, label, property);

        //各パラメータの取得
        var live2D=property.FindPropertyRelative("live2DParam");
        var blendShape = property.FindPropertyRelative("blendShapeName");
        var faceParts = property.FindPropertyRelative("faceParts");
        var sensitivity = property.FindPropertyRelative("sensitivity");

        //デフォルトの座標を取得
        float height = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;

        position.height = height;

        EditorGUI.PropertyField(position, live2D);
        position.y += height + spacing;

        EditorGUI.PropertyField(position,faceParts);
        position.y += height + spacing;

        EditorGUI.PropertyField(position,sensitivity);
        position.y += height + spacing;

        FaceParts category = (FaceParts)faceParts.enumValueIndex;

        var parameters = MediaPipeParameterGroup.GroupedParameters[category];

        if (!MediaPipeParameterGroup.GroupedParameters.TryGetValue(
    category, out var parameters2))
        {
            // 対応するカテゴリがない場合
            EditorGUI.EndProperty();
            return;
        }

        var options = parameters.Select(p => p.ToString()).ToArray();

        int selected = parameters.IndexOf((MediaPipeFaceParameter)blendShape.enumValueIndex);

        if (selected < 0) selected = 0;

        selected = EditorGUI.Popup(
            position,
            "Blend Shape",
            selected,
            options
        );

        blendShape.enumValueIndex = (int)parameters[selected];

        //inspectorの設定を終わる
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(
    SerializedProperty property,
    GUIContent label)
    {
        return (EditorGUIUtility.singleLineHeight +
                EditorGUIUtility.standardVerticalSpacing) * selectedIndex;
    }
}
