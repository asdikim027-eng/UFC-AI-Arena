using UnityEngine;

[RequireComponent(typeof(FighterMotor), typeof(ArcadeCombat), typeof(FighterStats))]
public class PlayerFighterController : MonoBehaviour
{
    private FighterMotor motor;
    private ArcadeCombat combat;
    private FighterStats stats;
    private Transform opponent;
    private Vector2 moveInput;

    private void Awake()
    {
        motor = GetComponent<FighterMotor>();
        combat = GetComponent<ArcadeCombat>();
        stats = GetComponent<FighterStats>();
    }

    public void SetOpponent(Transform value)
    {
        opponent = value;
        motor.SetTarget(value);
        combat.SetOpponent(value);
    }

    public void SetMove(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
    public void StopMove() => moveInput = Vector2.zero;
    public void Attack() { if (!stats.IsOut) combat.TryAction(); }

    private void Update()
    {
        if (stats.IsOut) { motor.SetMoveInput(Vector3.zero); return; }
        motor.SetMoveInput(new Vector3(moveInput.x, 0, moveInput.y));
        if (opponent != null) motor.FaceTarget();
    }
}
