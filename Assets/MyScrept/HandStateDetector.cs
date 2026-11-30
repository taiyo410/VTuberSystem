using UnityEngine;
using Mediapipe.Tasks.Vision.HandDetector;
using Mediapipe.Unity.Sample.HandLandmarkDetection;
using System.Collections;
using System.Collections.Generic;
using Mediapipe.Tasks.Components.Containers;

public enum FingerType
{
    Thumb = 0,
    Index = 1,
    Middle = 2,
    Ring = 3,
    Pinky = 4,
    Max = 5
}
public class HandStateDetector : MonoBehaviour
{
    private bool[] isFingerExtended  = new bool[(int)FingerType.Max];  // 親指、人差し指、中指、薬指、小指の順に格納
    public IReadOnlyList<bool> IsFingerExtended => isFingerExtended;    // IReadOnlyList<bool>を使用して、外部からの変更を防ぐ
    private HandLandmarkerRunner handLandmarker;

    void Start()
    {
        handLandmarker = FindAnyObjectByType<HandLandmarkerRunner>();
    }

    private void LateUpdate()
    {
        //1番はじめに検出した手を取得する
        List<NormalizedLandmarks> handLandmarks = handLandmarker.CurrentHandLandmarkerResult.handLandmarks;
        if (IsPointing(handLandmarks))
        {
            return;
        }

       // foreach (var handLandmark in handLandmarks)
       // {
            if (handLandmarks == null || handLandmarks.Count < 21)
            {
                return; // ランドマークが不足している場合はスキップ
            }
            //始めに検出した手のランドマークを取得
            List<NormalizedLandmark> landmarks = handLandmarks[0].landmarks;

            // 指の状態を判定
            isFingerExtended[(int)FingerType.Thumb] = IsFingerExtendedCalc(landmarks[1], landmarks[2], landmarks[3], landmarks[4]); // 親指
            isFingerExtended[(int)FingerType.Index] = IsFingerExtendedCalc(landmarks[5], landmarks[6], landmarks[7], landmarks[8]); // 人差し指
            isFingerExtended[(int)FingerType.Middle] = IsFingerExtendedCalc(landmarks[9], landmarks[10], landmarks[11], landmarks[12]); // 中指
            isFingerExtended[(int)FingerType.Ring] = IsFingerExtendedCalc(landmarks[13], landmarks[14], landmarks[15], landmarks[16]); // 薬指
            isFingerExtended[(int)FingerType.Pinky] = IsFingerExtendedCalc(landmarks[17], landmarks[18], landmarks[19], landmarks[20]); // 小指
        //}
    }

    public bool IsPointing(IList<NormalizedLandmarks> landmarks)
    {
        if (landmarks == null || landmarks.Count < 21)
        {
            return false; // ランドマークが不足している場合はfalseを返す
        }
        return true;
    }

    private float GetJointAngle(NormalizedLandmark joint1, NormalizedLandmark joint2, NormalizedLandmark joint3)
    {
        Vector2 v1 = new Vector2(joint1.x - joint2.x, joint1.y - joint2.y);
        Vector2 v2 = new Vector2(joint3.x - joint2.x, joint3.y - joint2.y);
        float angle = Vector2.Angle(v1, v2);
        return angle;
    }

    private bool IsFingerExtendedCalc(NormalizedLandmark mcp, NormalizedLandmark pip, NormalizedLandmark dip, NormalizedLandmark tip)
    {
        //指の第一関節と第二関節の角度を計算
        float pipAngle = GetJointAngle(mcp, pip, dip);
        float dipAngle = GetJointAngle(pip, dip, tip);

        //角度が一定の閾値より大きければ指が伸びていると判断
        return pipAngle > 160f && dipAngle > 160f;

    }

    private bool IsFingerBent(NormalizedLandmark mcp, NormalizedLandmark pip, NormalizedLandmark dip, NormalizedLandmark tip)
    {
        //指の第一関節と第二関節の角度を計算
        float pipAngle = GetJointAngle(mcp, pip, dip);
        float dipAngle = GetJointAngle(pip, dip, tip);
        //角度が一定の閾値より小さければ指が曲がっていると判断
        return pipAngle < 90f && dipAngle < 90f;
    }
    // Update is called once per frame


}
