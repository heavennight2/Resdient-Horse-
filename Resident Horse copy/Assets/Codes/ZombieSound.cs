
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ZombieSound : MonoBehaviour
{
    [Header("Zombie Sounds")]
    public AudioClip idleSound;
    public AudioClip attackSound;
    public AudioClip[] hurtSounds;

    [Header("Sound Settings")]
    public float minDelay = 3f;
    public float maxDelay = 7f;
    public float volume = 0.6f;

    private AudioSource audioSource;
    private float timer;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0.5f;

        timer = Random.Range(minDelay, maxDelay);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            if (!audioSource.isPlaying)
            {
                PlaySound(idleSound);
            }

            timer = Random.Range(minDelay, maxDelay);
        }
    }

    public void PlayAttack()
    {
        PlaySound(attackSound);
    }

    public void PlayHurt()
    {
        if (hurtSounds == null || hurtSounds.Length == 0)
            return;

        int index = Random.Range(0, hurtSounds.Length);

        PlaySound(hurtSounds[index]);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(clip, volume);
    }
}
