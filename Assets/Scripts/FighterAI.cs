using UnityEngine;

[RequireComponent(typeof(FighterMotor), typeof(ArcadeCombat), typeof(FighterStats))]
public class FighterAI : MonoBehaviour
{
    [SerializeField] private float preferredDistance = 1.5f;
    [SerializeField] private float thinkInterval = .28f;

    private FighterMotor motor;
    private ArcadeCombat combat;
    private FighterStats stats;
    private Transform opponent;
    private float nextThink;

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

    private void Update()
    {
        if (opponent == null || stats.IsOut)
        {
            motor.SetMoveInput(Vector3.zero);
            return;
        }

        motor.FaceTarget();
        if (Time.time < nextThink) return;
        nextThink = Time.time + thinkInterval;

        float distance = Vector3.Distance(transform.position, opponent.position);
        if (distance > preferredDistance)
        {
            Vector3 direction = opponent.position - transform.position;
            direction.y = 0f;
            motor.SetMoveInput(direction.normalized);
        }
        else
        {
            motor.SetMoveInput(Vector3.zero);
            if (Random.value > .22f) combat.TryAction();
        }
    }
}
