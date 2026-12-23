using UnityEngine;

namespace HolidayRun
{
    public sealed class AudioService : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource effectsSource;

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (musicSource == null || clip == null) return;
            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null) musicSource.Stop();
        }

        public void PlayEffect(AudioClip clip, float volume = 1f)
        {
            if (effectsSource == null || clip == null) return;
            effectsSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        public void SetMusicVolume(float volume)
        {
            if (musicSource != null) musicSource.volume = Mathf.Clamp01(volume);
        }

        public void SetEffectsVolume(float volume)
        {
            if (effectsSource != null) effectsSource.volume = Mathf.Clamp01(volume);
        }
    }
}
