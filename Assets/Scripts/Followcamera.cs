
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 4.5f, -8);
    public float smoothness = 6f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 position = target.TransformPoint(offset);

        transform.position = Vector3.Lerp(
            transform.position,
            position,
            smoothness * Time.deltaTime
        );

        transform.LookAt(target.position + Vector3.up);
    }
}
