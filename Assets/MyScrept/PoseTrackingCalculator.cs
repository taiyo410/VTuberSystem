using Mediapipe.Tasks.Vision.PoseLandmarker;
using Mediapipe.Unity.Sample.PoseLandmarkDetection;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public enum MediaPipePoseParameter
{
    None,               //何もない
    //上半身
    leftShoulder=11,
    rightShoulder,
    leftElbow,
    rightElbow,
    leftWrist,
    rightWrist,
    leftPinky,
    rightPinky,
    leftIndex,
    rightIndex,
    leftThumb,
    rightThumb,
    //下半身
    leftHip,
    rightHip,
    leftKnee,
    rightKnee,
    leftAnkle,
    rightAnkle,
    leftHeel,
    rightHeel,
    leftFootIndex,
    rightFootIndex

}

public class PoseTrackingCalculator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private PoseLandmarkerRunner poseLandmarkerRunner;

    // 顔全体のブレンドシェイプ情報をメンバ変数として保持
    public float BodyAngleX { get; private set; }
    public float BodyAngleY { get; private set; }
    public float BodyAngleZ { get; private set; }

    [SerializeField] private float minCutoff_ = 0.5f; //静止時の平滑化の強さ
    [SerializeField] private float beta_ = 0.0f; // 早く動いたときの平滑化の強さ
    private float dCutOff_ = 1.0f;//速さの推定値を平滑化する強さ

    private bool isInitialized_ = false; // One Euro Filterの初期化フラグ
    private float xPrev = 0.0f;            //前回のフィルタ後の値
    private float dxPrev = 0.0f;            //前回の平滑化後の速さ

    private Dictionary<MediaPipePoseParameter, Vector3> mediaPipeParameters = new Dictionary<MediaPipePoseParameter, Vector3>();
    //public float LeftEyeBlink { get; private set; }
    //public float RightEyeBlink { get; private set; }
    //public float MouthForm { get; private set; }
    //public float MouthOpen { get; private set; }
    //public float EyeBallX { get; private set; }
    //public float EyeBallY { get; private set; }

    public IReadOnlyDictionary<MediaPipePoseParameter, Vector3> BlendShapeValues
    {
        get { return mediaPipeParameters; }
    }

    public void AddMediaPipeParameter(MediaPipePoseParameter parameter, Vector3 value)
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
        poseLandmarkerRunner = FindAnyObjectByType<PoseLandmarkerRunner>();
    }

    // Update is called once per frame
    void Update()
    {
        //if (poseLandmarkerRunner.CurrentPoseLandmarkerResult.poseLandmarks!=null &&
        //    poseLandmarkerRunner.CurrentPoseLandmarkerResult.poseLandmarks.Count > 0)
        //{
        //    var poseShapes = poseLandmarkerRunner.CurrentPoseLandmarkerResult.poseLandmarks[0].landmarks;
        //    foreach (var poseShape in poseShapes)
        //    {
        //        //MediaPipeの文字列から列挙型に変換し、変換が成功したら結果を反映する
        //        if (System.Enum.TryParse(poseShape.name, out MediaPipePoseParameter result))
        //        {
        //            mediaPipeParameters[result] = new Vector3(poseShape.x, poseShape.y, poseShape.z);
        //        }
        //    }
        //}
        //肩の回転角度を計算
        UpdateShoulderTransformForMediaPipe(poseLandmarkerRunner.CurrentPoseLandmarkerResult);

    }
    private void UpdateShoulderTransformForMediaPipe(PoseLandmarkerResult result)
    {
        if (result.poseWorldLandmarks != null && result.poseWorldLandmarks.Count > 0)
        {
            var landmarks = result.poseWorldLandmarks[0].landmarks;
            // 必要なランドマークが存在するか確認
            if (landmarks == null || landmarks.Count <= 12)
            {
                Debug.LogWarning(
                    $"ランドマーク数が不足しています: {landmarks?.Count ?? 0}"
                );
                return;
            }

            //肩の位置を取得するためのインデックス
            const int leftShoulderIndex = 11;
            const int rightShoulderIndex = 12;


            Vector3 leftShoulder = new Vector3(landmarks[leftShoulderIndex].x, landmarks[leftShoulderIndex].y, landmarks[leftShoulderIndex].z);
            Vector3 rightShoulder = new Vector3(landmarks[rightShoulderIndex].x, landmarks[rightShoulderIndex].y, landmarks[rightShoulderIndex].z);
            Vector3 direction= rightShoulder - leftShoulder;

            //角度をそれぞれ計算
            float angleZ = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            float angleY = Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg;

            //角度をLive2d用に合わせる
            angleZ = angleZ > 0 ? angleZ - 180 : 180 + angleZ;
            angleY = angleY > 0 ? angleY - 180 : 180 + angleY;

            Vector3 targetShoulder = new Vector3(0, angleY, angleZ);
            Vector3 currentShoulder= new Vector3(BodyAngleX, BodyAngleY, BodyAngleZ);

            //フィルターをかけて滑らかにする
            BodyAngleZ = Filter(angleZ, Time.deltaTime);
            BodyAngleY = Filter(angleY, Time.deltaTime);

            Debug.Log($"BodyAngleX: {BodyAngleX}, BodyAngleY: {BodyAngleY}, BodyAngleZ: {BodyAngleZ}");
        } 
    }

    private Vector3 SmoothVector3(Vector3 current, Vector3 target, float smoothFactor)
    {
        return Vector3.Lerp(current, target, smoothFactor);
    }

    private Vector3 DeadZoneVector3(Vector3 current, Vector3 target,float deadZoneFactor)
    {
        Vector3 dir = target - current;
        if (Mathf.Abs(dir.magnitude) < deadZoneFactor)
        {
            return current;
        }
        return target;
    }

    private void OneEuroFilter(float minCutoff = 1.0f, float beta = 0.05f, float dCutOff = 1.0f)
    {
        this.minCutoff_ = minCutoff;
        this.beta_ = beta;
        this.dCutOff_ = dCutOff;
    }

    static float ComputeAlpha(float cutoff, float dt)
    {
        float r = 1f / (2f * Mathf.PI * cutoff);
        return 1f / (1f + r / dt);
    }

    private float Filter(float x,float dt)
    {
        //始めのみ初期化
        if(!isInitialized_)
        {
            isInitialized_ = true;
            xPrev = x;
            dxPrev = 0.0f;
            return x;
        }
        float dx = (x - xPrev) / dt;
        float aD = ComputeAlpha(dCutOff_, dt);
        float dxHat = Mathf.Lerp(dxPrev, dx, aD);

        float cutoff = minCutoff_ + beta_ * Mathf.Abs(dxHat);
        float a = ComputeAlpha(cutoff, dt);
        float xHat = Mathf.Lerp(xPrev, x, a);

        xPrev = xHat;
        dxPrev = dxHat;
        return xHat;
    }
}
