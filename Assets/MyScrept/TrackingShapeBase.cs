using UnityEngine;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.Motion;
using System.Collections.Generic;
using Live2D.Cubism.Framework;

public enum FaceParts
{
    None,       //何もない
    Brow,       //眉
    Cheek,      //頬
    Nose,       //華
    Eye,        //目
    Jaw,        //顎
    Mouth       //口 
}

public enum PoseParts
{
    None,       //何もない
    UpperBody,  //上半身
    LowerBody   //下半身
}


[System.Serializable]
public class FaceParameterMapping
{
    public CubismParameter live2DParam;
    public FaceParts faceParts;
    public MediaPipeFaceParameter blendShapeName;
    public float sensitivity = 1.0f; // 値のスケールを調整するためのフィールド
}

public class PoseParameterMapping
{
    public CubismParameter live2DParam;
    public FaceParts faceParts;
    public MediaPipePoseParameter blendShapeName;
}

public static class MediaPipeParameterGroup
{
    public static readonly Dictionary<FaceParts, List<MediaPipeFaceParameter>> GroupedParameters = new Dictionary<FaceParts, List<MediaPipeFaceParameter>>
    {
        { FaceParts.Brow, new List<MediaPipeFaceParameter> {
            MediaPipeFaceParameter.browDownLeft,
            MediaPipeFaceParameter.browDownRight,
            MediaPipeFaceParameter.browInnerUp,
            MediaPipeFaceParameter.browOuterUpLeft,
            MediaPipeFaceParameter.browOuterUpRight
        }},
        { FaceParts.Cheek, new List<MediaPipeFaceParameter> { 
            MediaPipeFaceParameter.cheekPuff, 
            MediaPipeFaceParameter.cheekSquintLeft,
            MediaPipeFaceParameter.cheekSquintRight 
        } },
        { FaceParts.Eye, new List<MediaPipeFaceParameter> { 
            MediaPipeFaceParameter.eyeBlinkLeft, 
            MediaPipeFaceParameter.eyeBlinkRight,
            MediaPipeFaceParameter.eyeLookDownLeft,
            MediaPipeFaceParameter.eyeLookDownRight, 
            MediaPipeFaceParameter.eyeLookInLeft,
            MediaPipeFaceParameter.eyeLookInRight, 
            MediaPipeFaceParameter.eyeLookOutLeft, 
            MediaPipeFaceParameter.eyeLookOutRight, 
            MediaPipeFaceParameter.eyeLookUpLeft, 
            MediaPipeFaceParameter.eyeLookUpRight, 
            MediaPipeFaceParameter.eyeSquintLeft, 
            MediaPipeFaceParameter.eyeSquintRight,
            MediaPipeFaceParameter.eyeWideLeft, 
            MediaPipeFaceParameter.eyeWideRight } },
        { FaceParts.Jaw, new List<MediaPipeFaceParameter> {
            MediaPipeFaceParameter.jawForward,
            MediaPipeFaceParameter.jawLeft,
            MediaPipeFaceParameter.jawOpen,
            MediaPipeFaceParameter.jawRight } },
        { FaceParts.Mouth, new List<MediaPipeFaceParameter> { 
            MediaPipeFaceParameter.mouthClose,
            MediaPipeFaceParameter.mouthDimpleLeft,
            MediaPipeFaceParameter.mouthDimpleRight,
            MediaPipeFaceParameter.mouthFrownRight,
            MediaPipeFaceParameter.mouthFrownLeft,
            MediaPipeFaceParameter.mouthFrownRight,
            MediaPipeFaceParameter.mouthFunnel,
            MediaPipeFaceParameter.mouthPucker,
            MediaPipeFaceParameter.mouthPressLeft, 
            MediaPipeFaceParameter.mouthPressRight,
            MediaPipeFaceParameter.mouthRollLower,
            MediaPipeFaceParameter.mouthRollUpper,
            MediaPipeFaceParameter.mouthShrugLower,
            MediaPipeFaceParameter.mouthShrugUpper,
            MediaPipeFaceParameter.mouthSmileLeft,
            MediaPipeFaceParameter.mouthSmileRight,
            MediaPipeFaceParameter.mouthStretchLeft,
            MediaPipeFaceParameter.mouthStretchRight,
            MediaPipeFaceParameter.mouthUpperUpLeft,
            MediaPipeFaceParameter.mouthUpperUpRight
        } },
        { FaceParts.Nose, new List<MediaPipeFaceParameter> {
            MediaPipeFaceParameter.noseSneerLeft,
            MediaPipeFaceParameter.noseSneerRight
        } },
        { FaceParts.None, new List<MediaPipeFaceParameter> {
            MediaPipeFaceParameter.None
        } }

    };
}

public abstract class TrackingShapeBase : MonoBehaviour
{
    //顔の角度
    public CubismParameter localFaceAngleX;
    public CubismParameter localFaceAngleY;
    public CubismParameter localFaceAngleZ;

    //身体
    public CubismParameter localBodyAngleX;
    public CubismParameter localBodyAngleY;
    public CubismParameter localBodyAngleZ;

    //呼吸
    public CubismParameter localBreath;

    //トラッキング計算クラスの参照
    protected FaceTrackingCalculator faceTrackingCalculator;
    protected PoseTrackingCalculator poseTrackingCalculator;

    //Live2Dのアニメーションの取得
    private MotionController motionController;

    [SerializeField]private List<FaceParameterMapping> parameterMappings;
    [SerializeField]private List<PoseParameterMapping> poseParameterMappings;
    private float fadeTime = 1.0f; // フェードイン・フェードアウトの時間
    private float currentFadeTime=1.0f;
    private float targetFadeTime=1.0f;

    private float breathCnt = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        faceTrackingCalculator = FindAnyObjectByType<FaceTrackingCalculator>();
        poseTrackingCalculator = FindAnyObjectByType<PoseTrackingCalculator>();
        foreach (var mapping in parameterMappings)
        {
            faceTrackingCalculator.AddMediaPipeParameter(mapping.blendShapeName, 0f); // 初期値を設定
        }
        motionController = FindAnyObjectByType<MotionController>();
    }


    private void LateUpdate()
    {
        UpdateFaceTrackingData();
        UpdatePoseTrackingData();

        if (motionController.IsPlaySpecificAnimation())
        {
            //アニメーション中の顔パラメーターはトラッキングを優先する
            localFaceAngleX.BlendToValue(CubismParameterBlendMode.Override, 0.0f, 0.0f);
            localFaceAngleY.BlendToValue(CubismParameterBlendMode.Override, 0.0f, 0.0f);
            localFaceAngleZ.BlendToValue(CubismParameterBlendMode.Override, 0.0f, 0.0f);
            foreach (var mapping in parameterMappings)
            {
                if (mapping.live2DParam != null)
                {
                    mapping.live2DParam.BlendToValue(CubismParameterBlendMode.Override, 0.0f, 0.0f);
                }
            }

        }
    }
    public void UpdateFaceTrackingData()
    {

        float smoothFactor = 0.9f; // この値を調整して滑らかさを制御
        foreach (var mapping in parameterMappings)
        {
            if(mapping.live2DParam != null)
            {
                //Calculatorから計算結果を取得
                float targetValue = faceTrackingCalculator.BlendShapeValues[mapping.blendShapeName];

                //Live2Dに挿入
                if (mapping.blendShapeName != MediaPipeFaceParameter.None)
                {
                    mapping.live2DParam.Value = targetValue * mapping.sensitivity; // sensitivityを掛ける
                    mapping.live2DParam.Value = SmoothParameter(mapping.live2DParam.Value, targetValue, smoothFactor);
                }
            }
        }

        if (localFaceAngleX != null) localFaceAngleX.Value = SmoothParameter(localFaceAngleX.Value, faceTrackingCalculator.FaceAngleX, smoothFactor);
        if (localFaceAngleY != null) localFaceAngleY.Value = SmoothParameter(localFaceAngleY.Value, faceTrackingCalculator.FaceAngleY, smoothFactor);
        if (localFaceAngleZ != null) localFaceAngleZ.Value = SmoothParameter(localFaceAngleZ.Value, faceTrackingCalculator.FaceAngleZ, smoothFactor);
        UpdateLive2DParameters();
    }

    private void UpdatePoseTrackingData()
    {
        float smoothFactor = 0.9f; // この値を調整して滑らかさを制御
        float smoothThreshold = 1.0f; // この値を調整してデッドゾーンの範囲を制御

        //MediaPipeから計算された角度を取得
        float targetAngleX = poseTrackingCalculator.BodyAngleX;
        float targetAngleY = poseTrackingCalculator.BodyAngleY;
        float targetAngleZ = poseTrackingCalculator.BodyAngleZ;

        //Live2Dのパラメータに挿入する前に、デッドゾーンを適用して滑らかにする
        float goalAngleX = DeadZone(localBodyAngleX.Value, targetAngleX, smoothThreshold);
        float goalAngleY = DeadZone(localBodyAngleY.Value, targetAngleY, smoothThreshold);
        float goalAngleZ = DeadZone(localBodyAngleZ.Value, targetAngleZ, smoothThreshold);

        //Live2Dのパラメータに挿入する前に、滑らかにする
        float angleX = SmoothParameter(localBodyAngleX.Value, targetAngleX, smoothFactor);
        float angleY = SmoothParameter(localBodyAngleY.Value, targetAngleY, smoothFactor);
        float angleZ = SmoothParameter(localBodyAngleZ.Value, targetAngleZ, smoothFactor);

        //クランプ処理を適用して、角度の範囲を制限する
        float clampedAngleX = Mathf.Clamp(angleX, -10f, 10f);
        float clampedAngleY = Mathf.Clamp(angleY, -10f, 10f);
        float clampedAngleZ = Mathf.Clamp(angleZ, -10f, 10f);

        if (localBodyAngleX != null) Apply(localBodyAngleX, clampedAngleX);
        if (localBodyAngleY != null) Apply(localBodyAngleY, clampedAngleY);
        if (localBodyAngleZ != null) Apply(localBodyAngleZ, clampedAngleZ);

        //呼吸のパラメータを更新
        if (localBreath != null)
        {
            breathCnt += Time.deltaTime;
            //localBreath.Value = Mathf.Lerp(0.0f,1.0f,Mathf.Sin(breathCnt));
        }
    }
    private float SmoothParameter(float currentValue, float targetValue, float smoothFactor)
    {
        return Mathf.Lerp(currentValue, targetValue, smoothFactor);
    }

    private float DeadZone(float currentValue, float targetValue,float threshold)
    {
        if (Mathf.Abs(currentValue - targetValue) < threshold)
        {
            return currentValue;
        }
        return targetValue;
    }
    public void SetTrackingEnable(bool enable)
    {
        targetFadeTime = enable ? 1.0f : 0.0f;
    }

    public void Apply(CubismParameter parameter,float trackedValue)
    {
        currentFadeTime=Mathf.MoveTowards(currentFadeTime, targetFadeTime, Time.deltaTime / fadeTime);
        parameter.BlendToValue(CubismParameterBlendMode.Override, trackedValue, currentFadeTime);
    }
    protected abstract void UpdateLive2DParameters();
}

