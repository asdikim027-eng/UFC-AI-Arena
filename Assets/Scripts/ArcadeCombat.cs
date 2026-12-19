using UnityEngine;
using System.Collections;

[RequireComponent(typeof(FighterStats))]
public class ArcadeCombat : MonoBehaviour
{
    [SerializeField] private float actionRange = 1.8f;
    [SerializeField] private float cooldown = .72f;
    [SerializeField] private float staminaCost = 11f;
    [SerializeField] private float arcadePoints = 9f;

    private FighterStats stats;
    private FighterStats opponentStats;
    private Transform opponent;
    private FighterVisualRig visualRig;
    private float nextActionTime;
    private bool busy;

    private void Awake()
    {
        stats = GetComponent<FighterStats>();
        visualRig = GetComponent<FighterVisualRig>();
    }

    public void SetOpponent(Transform value)
    {
        opponent = value;
        opponentStats = value != null ? value.GetComponent<FighterStats>() : null;
    }

    public bool TryAction()
    {
        if (busy || Time.time < nextActionTime || stats.IsOut ||
            opponent == null || opponentStats == null || opponentStats.IsOut)
            return false;

        if (Vector3.Distance(transform.position, opponent.position) > actionRange)
            return false;
        if (!stats.SpendStamina(staminaCost)) return false;

        nextActionTime = Time.time + cooldown;
        StartCoroutine(ActionRoutine());
        return true;
    }

    private IEnumerator ActionRoutine()
    {
        busy = true;
        if (visualRig != null) visualRig.PlayAction();
        yield return new WaitForSeconds(.22f);

        if (opponent != null && opponentStats != null && !opponentStats.IsOut &&
            Vector3.Distance(transform.position, opponent.position) <= actionRange + .25f)
            opponentStats.ReceiveArcadePoints(arcadePoints);

        yield return new WaitForSeconds(.14f);
        busy = false;
    }
}
