using UnityEngine;

// カメラを揺らす。追従スクリプトの後に動くようにして、邪魔をしない
[DefaultExecutionOrder(1000)]
public class CameraShake : MonoBehaviour
{
    private Vector3 lastOffset;
    private float endTime;
    private float magnitude;

    // duration秒のあいだ、strengthの強さで揺らす(ゲームが止まっていても動く)
    public void Shake(float duration, float strength)
    {
        endTime = Time.unscaledTime + duration;
        magnitude = strength;
    }

    // 前のフレームで足した揺れを、先に戻す
    private void Update()
    {
        transform.position -= lastOffset;
        lastOffset = Vector3.zero;
    }

    private void LateUpdate()
    {
        if (Time.unscaledTime >= endTime) return;

        Vector2 r = Random.insideUnitCircle * magnitude;
        lastOffset = new Vector3(r.x, r.y, 0f);
        transform.position += lastOffset;
    }
}