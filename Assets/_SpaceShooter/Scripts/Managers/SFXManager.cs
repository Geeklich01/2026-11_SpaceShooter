using UnityEngine;

[RequireComponent (typeof(AudioSource))]
public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    [Header("Audio Clips")]
    [SerializeField] private AudioClip playerShootClip;
    [SerializeField] private AudioClip playerHitClip;
    [SerializeField] private AudioClip enemyDeathClip;
    [SerializeField] private AudioClip gameOverClip;

    [Header("Pitch")]
    [SerializeField] private float minPitchDeviation = 0.92f;
    [SerializeField] private float maxPitchDeviation = 1.08f;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySFX(AudioClip clip, float volume = 1.0f, bool randomizePitch = false)
    {
        if (clip == null) return;

        audioSource.pitch = randomizePitch ? Random.Range(minPitchDeviation, maxPitchDeviation) : 1.0f;
        audioSource.PlayOneShot(clip, volume);
    }

    // Convinience methods - might require refactor
    public void PlayPlayerShoot() => PlaySFX(playerShootClip, 0.7f, randomizePitch: true);
    public void PlayEnemyDeath() => PlaySFX(enemyDeathClip, 0.8f, randomizePitch: true);
    public void PlayPlayerHit() => PlaySFX(playerHitClip, 0.9f, randomizePitch: true);
    public void PlayGameOver() => PlaySFX(gameOverClip, 1.0f, randomizePitch: true);
}
