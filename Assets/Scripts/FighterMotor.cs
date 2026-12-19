using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FighterMotor : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.25f;
    [SerializeField] private float turnSpeed = 600f;
    [SerializeField] private float arenaLimit = 4.25f;

    private Rigidbody body;
    private Vector3 moveInput;
    private Transform target;

    public bool IsMoving => moveInput.sqrMagnitude > 0.02f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    public void SetTarget(Transform value) => target = value;
    public void SetMoveInput(Vector3 value) => moveInput = Vector3.ClampMagnitude(value, 1f);

    public void FaceTarget()
    {
        if (target == null) return;
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion wanted = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, wanted, turnSpeed * Time.deltaTime);
    }

    private void FixedUpdate()
    {
        Vector3 next = body.position + moveInput * moveSpeed * Time.fixedDeltaTime;
        next.x = Mathf.Clamp(next.x, -arenaLimit, arenaLimit);
        next.z = Mathf.Clamp(next.z, -arenaLimit, arenaLimit);
        body.MovePosition(next);
    }
}
