using System.Collections;
using UnityEngine;

public class ScreenShakeController : MonoBehaviour
{
    [Header("Default Shake Settings")]
    [SerializeField, Min(0f)] private float defaultIntensity = 0.2f;
    [SerializeField, Min(0f)] private float defaultDuration = 0.15f;

    [Header("Toggle")]
    [SerializeField] private bool shakeEnabled = true;

    private Vector3 _basePosition;
    private Coroutine _shakeCoroutine;

    public bool IsShaking => _shakeCoroutine != null;

    public bool ShakeEnabled
    {
        get => shakeEnabled;
        set
        {
            shakeEnabled = value;
            if (!value) StopShake();
        }
    }

    private void Awake()
    {
        _basePosition = transform.localPosition;
    }

    private void OnDisable()
    {
        StopShake();
    }

    public void TriggerShake()
    {
        TriggerShake(defaultIntensity, defaultDuration);
    }

    public void TriggerShake(float intensity, float duration)
    {
        if (!shakeEnabled || !isActiveAndEnabled || intensity <= 0f || duration <= 0f)
        {
            return;
        }

        if (_shakeCoroutine != null)
        {
            StopCoroutine(_shakeCoroutine);
        }
        else
        {
            _basePosition = transform.localPosition;
        }

        _shakeCoroutine = StartCoroutine(ShakeRoutine(intensity, duration));
    }

    public void StopShake()
    {
        if (_shakeCoroutine == null) return;

        StopCoroutine(_shakeCoroutine);
        _shakeCoroutine = null;
        transform.localPosition = _basePosition;
    }

    private IEnumerator ShakeRoutine(float intensity, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float progress = elapsed / duration;
            float damper = (1f - progress) * (1f - progress); // Smoothly fades from 1 down to 0
            float currentIntensity = intensity * damper;

            Vector2 offset = Random.insideUnitCircle * currentIntensity;
            transform.localPosition = _basePosition + new Vector3(offset.x, offset.y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = _basePosition;
        _shakeCoroutine = null;
    }
}
