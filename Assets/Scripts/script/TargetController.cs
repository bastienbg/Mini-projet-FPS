using UnityEngine;

public class TargetFollow : MonoBehaviour
{
    public Transform source;
    public float damping = 15f;

    void LateUpdate()
    {
        if (!source) return;

        transform.position = Vector3.Lerp(
            transform.position,
            source.position,
            Time.deltaTime * damping
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            source.rotation,
            Time.deltaTime * damping
        );
    }
}
