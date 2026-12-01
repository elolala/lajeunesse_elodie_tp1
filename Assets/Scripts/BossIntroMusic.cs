using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class BossIntroMusic : MonoBehaviour
{
    [Header("Cutscene")]
    [SerializeField] private PlayableDirector intro;

    [Header("Musique")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip introMusic;
    [SerializeField] private AudioClip bossMusic;
    [SerializeField] private float crossfadeTime = 1.5f;

    [Header("Options")]
    [SerializeField] private bool stopAmbientOnStart = false;  // true = coupe des l'ouverture de la scene
    [SerializeField] private bool switchToBossMusicAfter = false;

    private bool started = false;

    void Start()
    {
        if (intro == null)
            intro = GetComponent<PlayableDirector>();

        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = 0f;
        }

        if (stopAmbientOnStart)
            StopAmbientMusic();
    }

    // Appele par le trigger
    public void PlayIntroMusic()
    {
        if (started)
            return;

        started = true;

        StopAmbientMusic();

        if (musicSource != null && introMusic != null)
        {
            musicSource.clip = introMusic;
            musicSource.volume = 0f;
            musicSource.Play();
            StartCoroutine(FadeVolume(1f, crossfadeTime));
        }

        if (intro != null)
        {
            intro.gameObject.SetActive(true);
            intro.Play();
            intro.stopped += OnIntroStopped;
        }
    }

    private void OnIntroStopped(PlayableDirector d)
    {
        intro.stopped -= OnIntroStopped;

        if (switchToBossMusicAfter)
            SwitchToBossMusic();
    }

    private void SwitchToBossMusic()
    {
        if (musicSource == null || bossMusic == null)
            return;

        musicSource.clip = bossMusic;
        musicSource.volume = 0f;
        musicSource.Play();
        StartCoroutine(FadeVolume(1f, crossfadeTime));
    }

    // Coupe les AudioSource en boucle de la scene
    private void StopAmbientMusic()
    {
        AudioSource[] all = FindObjectsOfType<AudioSource>();

        foreach (AudioSource src in all)
        {
            if (src == musicSource) continue;
            if (src.clip == null) continue;

            if (src.loop)
            {
                src.Stop();
                Debug.Log("[BossIntroMusic] Musique d'ambiance coupee : " + src.gameObject.name);
            }
        }
    }

    private IEnumerator FadeVolume(float target, float duration)
    {
        float start = musicSource.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }

        musicSource.volume = target;
    }
}
