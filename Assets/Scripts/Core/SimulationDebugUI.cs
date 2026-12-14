using UnityEngine;

public class SimulationDebugUI : MonoBehaviour
{
    [SerializeField] private SimulationController simulation;
    [SerializeField] private bool showPanel = true;
    [SerializeField] private Rect panelRect = new Rect(16f, 16f, 300f, 460f);

    private void OnGUI()
    {
        if (!showPanel || simulation == null) return;

        GUILayout.BeginArea(panelRect, "Screen Shake & Hit-Stop Controls", GUI.skin.window);

        if (GUILayout.Button("Attack Target (Space)"))
        {
            simulation.TriggerAttack();
        }

        if (GUILayout.Button("Damage Player (K)"))
        {
            simulation.TriggerPlayerDamage();
        }

        if (GUILayout.Button("Reset Scene (R)"))
        {
            simulation.ResetSimulation();
        }

        GUILayout.Space(8f);
        GUILayout.Label($"Time.timeScale: {Time.timeScale:F2}");

        if (simulation.TargetDummy != null)
        {
            GUILayout.Label($"TargetDummy Hits: {simulation.TargetDummy.HitCount} (Total: {simulation.TargetDummy.TotalDamageTaken})");
        }

        if (simulation.Player != null)
        {
            GUILayout.Label($"Player Hits: {simulation.Player.HitCount} (Total: {simulation.Player.TotalDamageTaken})");
        }

        GUILayout.Space(8f);

        if (simulation.ScreenShake != null)
        {
            simulation.ScreenShake.ShakeEnabled = GUILayout.Toggle(simulation.ScreenShake.ShakeEnabled, "Enable Screen Shake");
        }

        GUILayout.Label($"Attack Shake Intensity: {simulation.AttackShakeIntensity:F2}");
        simulation.AttackShakeIntensity = GUILayout.HorizontalSlider(simulation.AttackShakeIntensity, 0f, 1f);

        GUILayout.Label($"Attack Shake Duration: {simulation.AttackShakeDuration:F2}s");
        simulation.AttackShakeDuration = GUILayout.HorizontalSlider(simulation.AttackShakeDuration, 0f, 0.5f);

        GUILayout.Space(6f);

        if (simulation.HitStop != null)
        {
            simulation.HitStop.HitStopEnabled = GUILayout.Toggle(simulation.HitStop.HitStopEnabled, "Enable Hit-Stop");
        }

        GUILayout.Label($"Attack Hit-Stop Duration: {simulation.AttackHitStopDuration:F2}s");
        simulation.AttackHitStopDuration = GUILayout.HorizontalSlider(simulation.AttackHitStopDuration, 0f, 0.5f);

        GUILayout.Label($"Damage Hit-Stop Duration: {simulation.DamageHitStopDuration:F2}s");
        simulation.DamageHitStopDuration = GUILayout.HorizontalSlider(simulation.DamageHitStopDuration, 0f, 0.5f);

        GUILayout.Label($"Attack Hit-Stop Scale: {simulation.AttackHitStopScale:F2}");
        simulation.AttackHitStopScale = GUILayout.HorizontalSlider(simulation.AttackHitStopScale, 0f, 1f);

        GUILayout.EndArea();
    }
}