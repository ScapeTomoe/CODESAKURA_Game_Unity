using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 velocity;

    // キャラ交代のときに、追いかける相手を切り替えるために使う
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 goal = new Vector3(
            target.position.x,
            target.position.y,
            transform.position.z);

        transform.position = Vector3.SmoothDamp(
            transform.position, goal, ref velocity, smoothTime);
    }
}