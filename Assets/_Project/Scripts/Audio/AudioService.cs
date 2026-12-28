using UnityEngine;

namespace HolidayRun
{
    /// <summary>Temporary generated sound effects. Replace the clips with recorded audio later.</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class AudioService : MonoBehaviour
    {
        private const int SampleRate = 22050;

        private AudioSource source;
        private AudioClip coin, jump, hit, powerUp;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            coin = Tone("Coin", 990f, 1320f, 0.09f);
            jump = Tone("Jump", 300f, 620f, 0.16f);
            hit = Tone("Hit", 190f, 55f, 0.35f);
            powerUp = Tone("PowerUp", 440f, 1200f, 0.4f);
        }

        public void PlayCoin() => source.PlayOneShot(coin, 0.25f);
        public void PlayJump() => source.PlayOneShot(jump, 0.25f);
        public void PlayHit() => source.PlayOneShot(hit, 0.7f);
        public void PlayPowerUp() => source.PlayOneShot(powerUp, 0.4f);

        private static AudioClip Tone(string name, float fromHz, float toHz, float seconds)
        {
            var samples = new float[(int)(SampleRate * seconds)];
            float phase = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / samples.Length;
                phase += 2f * Mathf.PI * Mathf.Lerp(fromHz, toHz, t) / SampleRate;
                samples[i] = Mathf.Sin(phase) * (1f - t);
            }
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
