using UnityEngine;

public class DroneFollowerSimple : MonoBehaviour
{
    [Header("Refs")]
    public Transform followAnchor;
    public LayerMask obstacleMask;

    [Header("Move")]
    public float maxSpeed = 3.0f;
    public float accel = 8.0f;

    [Header("Avoid")]
    public float lookAhead = 2.0f;        // distance de test
    public float clearanceRadius = 0.30f; // rayon du SphereCast
    public int samples = 16;              // nb de directions testées
    public float coneAngleDeg = 60f;      // ouverture du cône

    Vector3 _vel;
    Vector3 _prevDir;

    void Awake()
    {
        _prevDir = transform.forward.sqrMagnitude > 1e-6f ? transform.forward : Vector3.forward;
    }

    void FixedUpdate()
    {
        if (!followAnchor) return;

        Vector3 pos = transform.position;
        Vector3 target = followAnchor.position;

        Vector3 toT = target - pos;
        float dist = toT.magnitude;

        // direction "idéale" vers la cible
        Vector3 desiredDir = (dist > 1e-4f) ? (toT / dist) : _prevDir;

        // trouver une direction libre (ou stop si rien)
        Vector3 bestDir = FindFreeDirection(pos, desiredDir);

        if (bestDir == Vector3.zero)
        {
            // Rien de faisable => on freine/stop (évite le drone qui part à l’infini)
            _vel = Vector3.MoveTowards(_vel, Vector3.zero, accel * Time.fixedDeltaTime);
        }
        else
        {
            _prevDir = bestDir;

            // "Arrivée" simple : ralentit quand on est proche
            float desiredSpeed = Mathf.Min(maxSpeed, dist);
            Vector3 desiredVel = bestDir * desiredSpeed;

            _vel = Vector3.MoveTowards(_vel, desiredVel, accel * Time.fixedDeltaTime);
        }

        transform.position += _vel * Time.fixedDeltaTime;

        if (_vel.sqrMagnitude > 1e-4f)
            transform.forward = _vel.normalized;
    }

    Vector3 FindFreeDirection(Vector3 origin, Vector3 toward)
    {
        // 1) on essaie direct vers la cible
        if (IsClear(origin, toward)) return toward;

        // 2) sinon on échantillonne un cône autour de toward
        Vector3 axis = toward.normalized;

        Vector3 ortho1 = Vector3.Cross(axis, Vector3.up);
        if (ortho1.sqrMagnitude < 1e-4f) ortho1 = Vector3.Cross(axis, Vector3.right);
        ortho1.Normalize();
        Vector3 ortho2 = Vector3.Cross(axis, ortho1).normalized;

        float maxA = coneAngleDeg * Mathf.Deg2Rad;

        float bestScore = float.PositiveInfinity;
        Vector3 best = Vector3.zero;

        // 2 anneaux simples : rapide et stable
        for (int ring = 1; ring <= 2; ring++)
        {
            float t = ring / 2f;
            float a = t * maxA;
            float sinA = Mathf.Sin(a);
            float cosA = Mathf.Cos(a);

            int perRing = Mathf.Max(6, samples / 2);
            for (int i = 0; i < perRing; i++)
            {
                float phi = (2f * Mathf.PI) * (i / (float)perRing);

                Vector3 dir =
                    axis * cosA +
                    (ortho1 * Mathf.Cos(phi) + ortho2 * Mathf.Sin(phi)) * sinA;

                dir.Normalize();

                if (!IsClear(origin, dir)) continue;

                // score = préfère aller vers la cible + évite virages brutaux
                float turnPenalty = Vector3.Angle(_prevDir, dir) * 0.01f; // léger
                float score = turnPenalty; // pas besoin de plus : on veut juste une direction libre

                if (score < bestScore)
                {
                    bestScore = score;
                    best = dir;
                }
            }
        }

        return best; // zéro si rien
    }

    bool IsClear(Vector3 origin, Vector3 dir)
    {
        return !Physics.SphereCast(
            origin,
            clearanceRadius,
            dir,
            out _,
            lookAhead,
            obstacleMask,
            QueryTriggerInteraction.Ignore
        );
    }
}
