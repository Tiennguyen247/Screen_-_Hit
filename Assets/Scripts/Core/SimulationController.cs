using UnityEngine;
using UnityEngine.InputSystem;

public class SimulationController : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private CombatTarget player;
    [SerializeField] private CombatTarget targetDummy;

    [SerializeField] private ScreenShakeController screenShake;

    [SerializeField] private HitStopController hitStop;

    [Header("Simulation Settings")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private int playerDamage = 15;

    [Header("Controls")]
    [SerializeField] private Key attackKey = Key.Space;
    [SerializeField] private Key damageKey = Key.K;
    [SerializeField] private Key resetKey = Key.R;

    [Header("Screen Shake Settings")]
    [SerializeField, Min(0f)] private float attackShakeIntensity = 0.50f;
    [SerializeField, Min(0f)] private float attackShakeDuration = 0.12f;
    [SerializeField, Min(0f)] private float damageShakeIntensity = 0.30f;
    [SerializeField, Min(0f)] private float damageShakeDuration = 0.22f;

    [Header("Hit-Stop Settings")]
    [SerializeField, Range(0f, 1f)] private float attackHitStopScale = 0.25f;
    [SerializeField, Min(0f)] private float attackHitStopDuration = 0.35f;
    [SerializeField, Range(0f, 1f)] private float damageHitStopScale = 0f;
    [SerializeField, Min(0f)] private float damageHitStopDuration = 0.8f;

    public CombatTarget Player => player;
    public CombatTarget TargetDummy => targetDummy;
    public ScreenShakeController ScreenShake => screenShake;
    public HitStopController HitStop => hitStop;

    public float AttackShakeIntensity { get => attackShakeIntensity; set => attackShakeIntensity = Mathf.Max(0f, value); }
    public float AttackShakeDuration { get => attackShakeDuration; set => attackShakeDuration = Mathf.Max(0f, value); }
    public float DamageShakeIntensity { get => damageShakeIntensity; set => damageShakeIntensity = Mathf.Max(0f, value); }
    public float DamageShakeDuration { get => damageShakeDuration; set => damageShakeDuration = Mathf.Max(0f, value); }

    public float AttackHitStopDuration { get => attackHitStopDuration; set => attackHitStopDuration = Mathf.Max(0f, value); }
    public float DamageHitStopDuration { get => damageHitStopDuration; set => damageHitStopDuration = Mathf.Max(0f, value); }
    public float AttackHitStopScale { get => attackHitStopScale; set => attackHitStopScale = Mathf.Clamp01(value); }
    public float DamageHitStopScale { get => damageHitStopScale; set => damageHitStopScale = Mathf.Clamp01(value); }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current[attackKey].wasPressedThisFrame)
        {
            TriggerAttack();
        }

        if (Keyboard.current[damageKey].wasPressedThisFrame)
        {
            TriggerPlayerDamage();
        }

        if (Keyboard.current[resetKey].wasPressedThisFrame)
        {
            ResetSimulation();
        }
    }

    public void TriggerAttack()
    {
        if (targetDummy == null)
        {
            Debug.LogWarning("TargetDummy is not assigned in the Inspector.");
            return;
        }

        Debug.Log("Player attacked TargetDummy.");
        targetDummy.TakeHit(attackDamage);

        if (screenShake != null)
        {
            screenShake.TriggerShake(attackShakeIntensity, attackShakeDuration);
        }

        if (hitStop != null)
        {
            hitStop.TriggerHitStop(attackHitStopScale, attackHitStopDuration);
        }
    }

    public void TriggerPlayerDamage()
    {
        if (player == null)
        {
            Debug.LogWarning("Player is not assigned in the Inspector.");
            return;
        }

        Debug.Log("Player took damage.");
        player.TakeHit(playerDamage);

        if (screenShake != null)
        {
            screenShake.TriggerShake(damageShakeIntensity, damageShakeDuration);
        }

        if (hitStop != null)
        {
            hitStop.TriggerHitStop(damageHitStopScale, damageHitStopDuration);
        }
    }

    public void ResetSimulation()
    {
        if (player != null) player.ResetState();
        if (targetDummy != null) targetDummy.ResetState();

        if (screenShake != null)
        {
            screenShake.StopShake();
        }

        if (hitStop != null)
        {
            hitStop.StopHitStop();
        }

        Debug.Log("Simulation reset.");
    }

}
