using Live2D.Cubism.Framework.Motion;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class MotionData
{
    [SerializeField] private AnimationClip animationClip;
    public bool[] isExtend = new bool[(int)FingerType.Max]; // 指の状態を格納する配列

    public AnimationClip AnimationClip => animationClip;
}

public class MotionController : MonoBehaviour
{
    private HandStateDetector handState;                        //手の状態を検出するクラスのインスタンス
    [SerializeField] private List<MotionData> motion3Json;      //モーションデータを格納するリスト
    [SerializeField] private AnimationClip defaultAnimationClip;//デフォルトのアニメーションを格納する変数
    private CubismMotionController live2DAnimController;        //Live2Dのアニメーションを制御するクラスのインスタンス
    private AnimationClip currentAnimationClip;                 //現在再生中のアニメーションを格納する変数
    private TrackingShapeBase trackingShapeBase;                // TrackingShapeBaseのインスタンスを保持する変数

    void Start()
    {
        handState = FindAnyObjectByType<HandStateDetector>();
        live2DAnimController=FindAnyObjectByType<CubismMotionController>();
        trackingShapeBase = FindAnyObjectByType<TrackingShapeBase>();

        PlayLive2DAnimation(defaultAnimationClip, 0, CubismMotionPriority.PriorityIdle, false);
        currentAnimationClip = defaultAnimationClip; // 現在のアニメーションを更新
    }

    void LateUpdate()
    {
        IReadOnlyList<bool> isFingerStates = handState.IsFingerExtended;

        if(!IsPlaySpecificAnimation() || !live2DAnimController.IsPlayingAnimation())
        {
            trackingShapeBase.SetTrackingEnable(true); // トラッキングを有効化
            PlayLive2DAnimation(defaultAnimationClip,0,CubismMotionPriority.PriorityIdle,false);
            currentAnimationClip = defaultAnimationClip; // 現在のアニメーションを更新
        }

        //指の状態を一時保存するリストを作成
        foreach (var motion in motion3Json)
        {
            bool isMatch = true;
            for (int i=0;i<motion.isExtend.Count();i++)
            {
                bool shouldBeExtended = motion.isExtend[i];
                if (isFingerStates[i] != shouldBeExtended)
                {
                    isMatch = false;
                    break;
                }
            }

            if (isMatch && !IsPlaySpecificAnimation())
            {
                //アニメーション再生処理
                trackingShapeBase.SetTrackingEnable(false); // トラッキングを無効化
                PlayLive2DAnimation(motion.AnimationClip,0,CubismMotionPriority.PriorityNormal,false);
                currentAnimationClip = motion.AnimationClip; // 現在のアニメーションを更新
                break; // 一致するモーションが見つかったらループを抜ける
            }
        }
    }

    public bool IsPlaySpecificAnimation()
    {
        return currentAnimationClip != defaultAnimationClip;
    }

    private void PlayLive2DAnimation(AnimationClip clip,int layerIndex=0,int priority=CubismMotionPriority.PriorityNormal,bool loop=false)
    {
        if(currentAnimationClip == clip)
        {
            return; // すでに再生中のアニメーションと同じ場合は何もしない
        }
        live2DAnimController.PlayAnimation(clip, layerIndex, priority, loop);
        currentAnimationClip = clip; // 現在のアニメーションを更新
    }
}
