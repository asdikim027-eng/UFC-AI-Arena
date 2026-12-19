using UnityEngine;
using System;

public class FighterStats : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaRecovery = 17f;

    public float Health { get; private set; }
    public float Stamina { get; private set; }
    public bool IsOut => Health <= 0f;

    public event Action<FighterStats> KnockedOut;
    public event Action<FighterStats> Changed;

    private void Awake()
    {
        Health = maxHealth;
        Stamina = maxStamina;
    }

    private void Update()
    {
        if (IsOut) return;
        float before = Stamina;
        Stamina = Mathf.Min(maxStamina, Stamina + staminaRecovery * Time.deltaTime);
        if (!Mathf.Approximately(before, Stamina)) Changed?.Invoke(this);
    }

    public bool SpendStamina(float amount)
    {
        if (IsOut || Stamina < amount) return false;
        Stamina -= amount;
        Changed?.Invoke(this);
        return true;
    }

    // Fictional arcade points only; this does not model real injuries or anatomy.
    public void ReceiveArcadePoints(float amount)
    {
        if (IsOut) return;
        Health = Mathf.Max(0f, Health - amount);
        Changed?.Invoke(this);
        if (IsOut) KnockedOut?.Invoke(this);
    }

    public void ResetStats()
    {
        Health = 100f;
        Stamina = 100f;
        Changed?.Invoke(this);
    }
}
