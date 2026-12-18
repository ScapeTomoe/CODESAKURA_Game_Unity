using UnityEngine;

public class CameraController : MonoBehaviour
{
    // 追いかける相手(Inspectorで設定する)
    [SerializeField] private Transform target;

    // 小さいほどキビキビ、大きいほどゆったり追いかける
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 velocity;

    private void LateUpdate()
    {
        if (target == null) return;

        // Zはカメラの今の値のまま、XとYだけ相手に合わせる
        Vector3 goal = new Vector3(
            target.position.x,
            target.position.y,
            transform.position.z);

        transform.position = Vector3.SmoothDamp(
            transform.position, goal, ref velocity, smoothTime);
    }
}