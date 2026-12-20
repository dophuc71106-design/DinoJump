using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField] private AudioSource effectAudioSource;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip tapClip;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip crackClip;

    private bool hasPlayEffectSound = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        effectAudioSource.Stop();
        hasPlayEffectSound = true;
    }

    public bool HasPlayEffectSound()
    {
        return hasPlayEffectSound;
    }

    public void SetHasPlayEffectSound(bool value)
    {
        hasPlayEffectSound = value;
    }

    public void PlayJumpClip()
    {
        effectAudioSource.PlayOneShot(jumpClip);
    }

    public void PlayTapClip()
    {
        effectAudioSource.PlayOneShot(tapClip);
    }

    public void PlayHurtClip()
    {
        effectAudioSource.PlayOneShot(hurtClip);
    }

    public void PlayCrackClip()
    {
        effectAudioSource.PlayOneShot(crackClip);
    }
}