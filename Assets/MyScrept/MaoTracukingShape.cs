using Live2D.Cubism.Core;
using Unity.VisualScripting;
using UnityEngine;

public class MaoTracukingShape : TrackingShapeBase
{
    public CubismParameter mouth_I;
    protected override void Start()
    {
        base.Start();

        //「い」の形を判定するために、唇の左右のストレッチを追加
        faceTrackingCalculator.AddMediaPipeParameter(MediaPipeFaceParameter.mouthStretchLeft, 0f);
        faceTrackingCalculator.AddMediaPipeParameter(MediaPipeFaceParameter.mouthStretchRight, 0f);
    }
    protected override void UpdateLive2DParameters()
    {
        if(mouth_I!= null)
        {
            //ストレッチの値のスケール(かなり値が変化しずらいので大きい値推奨)
            float scale = 7.0f;
            float mouthStretchRight = faceTrackingCalculator.BlendShapeValues[MediaPipeFaceParameter.mouthStretchRight] * scale;
            float mouthStretchLeft= faceTrackingCalculator.BlendShapeValues[MediaPipeFaceParameter.mouthStretchLeft] * scale;
            mouth_I.Value = (mouthStretchRight + mouthStretchLeft) / 2.0f;

            //Debug.Log($"mouthStretchRight: {mouthStretchRight}, mouthStretchLeft: {mouthStretchLeft}, mouth_I: {mouth_I.Value}");
        }
    }
}
