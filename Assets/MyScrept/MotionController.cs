using Live2D.Cubism.Framework.Json;
using Live2D.Cubism.Framework.Motion;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class MotionData
{
    [SerializeField] 
    private List<FingerType> fingerType;
    [SerializeField]
    private AnimationClip animationClip; 
    public IReadOnlyList<FingerType> FingerTypes => fingerType;
    public AnimationClip AnimationClip => animationClip;
}

public class MotionController : MonoBehaviour
{
    private HandStateDetector handState;
    [SerializeField] private List<MotionData> motion3Json;
    [SerializeField] private CubismMotionController live2DAnimController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        handState = FindAnyObjectByType<HandStateDetector>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        IReadOnlyList<bool> isFingerStates = handState.IsFingerExtended;

        //指の状態を一時保存するリストを作成
        foreach (var motion in motion3Json)
        {
            bool isMatch = true;
            for (int i=0;i<motion.FingerTypes.Count;i++)
            {
                bool shouldBeExtended = motion.FingerTypes.Contains((FingerType)i);
                if (isFingerStates[i] != shouldBeExtended)
                {
                    isMatch = false;
                    break;
                }
            }

            if (isMatch)
            {
                //アニメーション再生処理
                live2DAnimController.PlayAnimation(motion.AnimationClip);
                break; // 一致するモーションが見つかったらループを抜ける
            }
        }
    }
}
