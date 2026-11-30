using Mediapipe.Tasks.Vision.FaceLandmarker;
using Mediapipe.Tasks.Vision.FaceLandmarker.Proto;
using Mediapipe.Unity.Sample.FaceLandmarkDetection;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public enum MediaPipeFaceParameter
{
    None,               //何もない

    // Brow（眉）
    browDownLeft,
    browDownRight,
    browInnerUp,
    browOuterUpLeft,
    browOuterUpRight,   
    // Cheek（頬）         
    cheekPuff,          
    cheekSquintLeft,    
    cheekSquintRight,   
    // Eye（目）
    eyeBlinkLeft,       
    eyeBlinkRight,      
    eyeLookDownLeft,    
    eyeLookDownRight,      
    eyeLookInLeft,      
    eyeLookInRight,     
    eyeLookOutLeft,     
    eyeLookOutRight,    
    eyeLookUpLeft,      
    eyeLookUpRight,     
    eyeSquintLeft,      
    eyeSquintRight,     
    eyeWideLeft,        
    eyeWideRight,       
    // Jaw（顎）
    jawForward,        
    jawLeft,           
    jawOpen,           
    jawRight,          

    // Mouth（口）
    mouthClose,        
    mouthDimpleLeft,   
    mouthDimpleRight,  
    mouthFrownLeft,    
    mouthFrownRight,   
    mouthFunnel,       
    mouthLeft,         
    mouthLowerDownLeft, 
    mouthLowerDownRight, 
    mouthPressLeft,    
    mouthPressRight,   
    mouthPucker,       
    mouthRight,        
    mouthRollLower,    
    mouthRollUpper,    
    mouthShrugLower,   
    mouthShrugUpper,   
    mouthSmileLeft,    
    mouthSmileRight,   
    mouthStretchLeft,  
    mouthStretchRight, 
    mouthUpperUpLeft,  
    mouthUpperUpRight, 

    // Nose（鼻）
    noseSneerLeft,     
    noseSneerRight     
}

public class FaceTrackingCalculator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private FaceLandmarkerRunner faceLandMarkerRunner;

    // 顔全体のブレンドシェイプ情報をメンバ変数として保持
    public float FaceAngleX { get; private set; }
    public float FaceAngleY { get; private set; }
    public float FaceAngleZ { get; private set; }

    private Dictionary<MediaPipeFaceParameter, float> mediaPipeParameters = new Dictionary<MediaPipeFaceParameter, float>();
    //public float LeftEyeBlink { get; private set; }
    //public float RightEyeBlink { get; private set; }
    //public float MouthForm { get; private set; }
    //public float MouthOpen { get; private set; }
    //public float EyeBallX { get; private set; }
    //public float EyeBallY { get; private set; }

    public IReadOnlyDictionary<MediaPipeFaceParameter, float> BlendShapeValues
    {
        get { return mediaPipeParameters; }
    }

    public void AddMediaPipeParameter(MediaPipeFaceParameter parameter, float value)
    {
        //そのキーが既に含まれていたら値を更新し、含まれていなければ新しく追加する
        if (mediaPipeParameters.ContainsKey(parameter))
        {
            mediaPipeParameters[parameter] = value;
        }
        else
        {
            mediaPipeParameters.Add(parameter, value);
        }
    }

    void Start()
    {
        faceLandMarkerRunner = FindAnyObjectByType<FaceLandmarkerRunner>();
    }

    // Update is called once per frame
    void Update()
    {
        if (faceLandMarkerRunner.CurrentFaceLandmarkerResult.faceBlendshapes != null &&
            faceLandMarkerRunner.CurrentFaceLandmarkerResult.faceBlendshapes.Count > 0)
        {
            var blendShapes = faceLandMarkerRunner.CurrentFaceLandmarkerResult.faceBlendshapes[0].categories;
            foreach (var blendShape in blendShapes)
            {
                //MediaPipeの文字列から列挙型に変換し、変換が成功したら結果を反映する
                if (System.Enum.TryParse(blendShape.categoryName,out MediaPipeFaceParameter result))
                {
                    mediaPipeParameters[result] = blendShape.score;
                }
            }
            mediaPipeParameters[MediaPipeFaceParameter.eyeBlinkLeft] = ScoreInvert(mediaPipeParameters[MediaPipeFaceParameter.eyeBlinkLeft]);
            mediaPipeParameters[MediaPipeFaceParameter.eyeBlinkRight] = ScoreInvert(mediaPipeParameters[MediaPipeFaceParameter.eyeBlinkRight]);
            mediaPipeParameters[MediaPipeFaceParameter.mouthFunnel] = 0.5f;
            mediaPipeParameters[MediaPipeFaceParameter.eyeLookDownRight] *= -1.0f;
            //mediaPipeParameters[MediaPipeParameter.jawOpen] = Mathf.Clamp01(mediaPipeParameters[MediaPipeParameter.jawOpen] * 10.0f);
        }
        //顔の回転角度を計算
        UpdateFaceTransformForMediaPipe(faceLandMarkerRunner.CurrentFaceLandmarkerResult);

    }
    private void UpdateFaceTransformForMediaPipe(FaceLandmarkerResult result)
    {
        if(result.facialTransformationMatrixes!=null&&result.facialTransformationMatrixes.Count>0)
        {
            //最初の顔に対する変換行列を取得
            var facialMatrix = result.facialTransformationMatrixes[0];

            //Matrix4x4からQuaternionに変換
            Quaternion faceRot= MatrixToQuaternion(facialMatrix);

            //X,Y,Z軸回転角度を計算
            //Yはだいたい正面が180,上に向けば値が小さくなり、下に向けば値が大きくなる
            Vector3 eularAngles=faceRot.eulerAngles;
            float x = NormalizeAngle(eularAngles.x);
            float y = NormalizeAngle(eularAngles.y);
            float z = NormalizeAngle(eularAngles.z);
            FaceAngleX = x;
            FaceAngleY = -y;
            FaceAngleZ = -z;
        }
    }

    private Quaternion MatrixToQuaternion(Matrix4x4 matrix)
    {
        //Matrix4x4からQuaternionに変換するユーティリティ関数
        return Quaternion.LookRotation(matrix.GetColumn(2), matrix.GetColumn(1));
    }

    private float ScoreInvert(float score)
    {
        return 1 - score;
    }

    private float NormalizeAngle(float angle)
    {
        if(angle>180)
        {
            return angle - 360;
        }
        return angle;
    }
}
