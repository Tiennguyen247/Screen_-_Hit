using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CombatTarget : MonoBehaviour
{
    [Header("Hit Feedback")]
    [SerializeField] private Color hitFlashColor = Color.white;
    [SerializeField] private float flashDuration = 0.12f;

    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;
    private Vector3 _originalPosition;
    private float _flashTimer;

    public int HitCount { get; private set; }
    public int TotalDamageTaken { get; private set; }

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalColor = _spriteRenderer.color;
        _originalPosition = transform.position;
    }

    private void Update()
    {
        if (_flashTimer <= 0f) return;
        _flashTimer -= Time.deltaTime;

        if (_flashTimer <= 0f)
        {
            _spriteRenderer.color = _originalColor;
        }
    }

    public void TakeHit(int damage)
    {
        if (damage < 0) damage = 0;

        HitCount++;
        TotalDamageTaken += damage;

        if (flashDuration > 0f)
        {
            _spriteRenderer.color = hitFlashColor;
            _flashTimer = flashDuration;
            Debug.Log($"[{gameObject.name}] Took {damage} damage | Hits: {HitCount} | Total: {TotalDamageTaken}");
        }
    }

    public void ResetState()
    {
        HitCount = 0;
        TotalDamageTaken = 0;
        _flashTimer = 0f;

        _spriteRenderer.color = _originalColor;
        transform.position = _originalPosition;

        Debug.Log($"[{gameObject.name}] Reset to initial state.");
    }
}
