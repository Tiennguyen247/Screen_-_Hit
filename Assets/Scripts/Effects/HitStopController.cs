using System.Collections;
using UnityEngine;

public class HitStopController : MonoBehaviour
{
    [Header("Default Hit-Stop Settings")]
    [SerializeField, Range(0f, 1f)] private float defaultTimeScale = 0f;
    [SerializeField, Min(0f)] private float defaultDuration = 0.08f;

    [Header("Options")]
    [SerializeField] private bool hitStopEnabled = true;
    [SerializeField] private bool logEvents = true;

    private Coroutine _hitStopCoroutine;
    private float _previousTimeScale = 1f;

    public bool IsHitStopping => _hitStopCoroutine != null;
    public float CurrentTimeScale => Time.timeScale;

    public bool HitStopEnabled
    {
        get => hitStopEnabled;
        set
        {
            hitStopEnabled = value;
            if (!value) StopHitStop();
        }
    }

    private void OnDisable()
    {
        StopHitStop();
    }

    public void TriggerHitStop()
    {
        TriggerHitStop(defaultTimeScale, defaultDuration);
    }

    public void TriggerHitStop(float targetTimeScale, float duration)
    {
        if (!hitStopEnabled || !isActiveAndEnabled || duration <= 0f)
        {
            return;
        }

        if (_hitStopCoroutine != null)
        {
            StopCoroutine(_hitStopCoroutine);
        }
        else
        {
            _previousTimeScale = Time.timeScale;
        }

        float safeTargetScale = Mathf.Min(Mathf.Clamp01(targetTimeScale), _previousTimeScale);
        _hitStopCoroutine = StartCoroutine(HitStopRoutine(safeTargetScale, duration));
    }

    public void StopHitStop()
    {
        if (_hitStopCoroutine == null) return;

        StopCoroutine(_hitStopCoroutine);
        _hitStopCoroutine = null;
        RestoreTimeScale();
    }

    private IEnumerator HitStopRoutine(float targetTimeScale, float duration)
    {
        Time.timeScale = targetTimeScale;

        if (logEvents)
        {
            Debug.Log($"Started | scale={targetTimeScale:F2} | duration={duration:F2}s (will restore to {_previousTimeScale:F2})");
        }

        yield return new WaitForSecondsRealtime(duration);

        _hitStopCoroutine = null;
        RestoreTimeScale();
    }

    private void RestoreTimeScale()
    {
        Time.timeScale = _previousTimeScale;

        if (logEvents)
        {
            Debug.Log($"Ended | Time.timeScale restored to {Time.timeScale:F2}");
        }
    }
}
