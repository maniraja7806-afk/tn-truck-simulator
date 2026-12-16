using UnityEngine;
using TNTruckSim.Input;
using TNTruckSim.Physics;

namespace TNTruckSim.Audio
{
    /// <summary>
    /// Synthesized/WAV-backed truck audio controller driven by engine RPM, horn, air brakes, and collisions.
    /// </summary>
    public class TruckAudioController : MonoBehaviour
    {
        public TruckPhysicsController truck;
        public AudioSource engineSource;
        public AudioSource sfxSource;
        public AudioSource ambienceSource;

        public AudioClip dieselIdleClip;
        public AudioClip hornClip;
        public AudioClip airBrakeClip;
        public AudioClip indicatorClip;
        public AudioClip collisionClip;

        private float _indicatorTickTimer;

        private void Start()
        {
            if (engineSource != null && dieselIdleClip != null)
            {
                engineSource.clip = dieselIdleClip;
                engineSource.loop = true;
                engineSource.Play();
            }

            if (truck != null)
            {
                truck.OnAirBrakeReleased += () => PlayOneShot(airBrakeClip, 0.7f);
                truck.OnCollisionImpact += impact => PlayOneShot(collisionClip, Mathf.Clamp01(impact / 15f));
            }
        }

        private void Update()
        {
            if (truck == null) return;

            if (engineSource != null)
            {
                float rpmNorm = Mathf.InverseLerp(600f, 2400f, truck.EngineRpm);
                engineSource.pitch = Mathf.Lerp(0.75f, 1.85f, rpmNorm);
                engineSource.volume = Mathf.Lerp(0.45f, 0.85f, rpmNorm);
            }

            if (InputManager.Instance != null && InputManager.Instance.GetDown(GameAction.Horn))
            {
                PlayOneShot(hornClip, 0.9f);
            }

            if (truck.LeftIndicatorOn || truck.RightIndicatorOn)
            {
                _indicatorTickTimer += Time.deltaTime;
                if (_indicatorTickTimer >= 0.45f)
                {
                    _indicatorTickTimer = 0f;
                    PlayOneShot(indicatorClip, 0.4f);
                }
            }
        }

        private void PlayOneShot(AudioClip clip, float vol)
        {
            if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip, vol);
        }
    }
}
