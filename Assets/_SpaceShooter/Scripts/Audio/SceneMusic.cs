using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    [SerializeField] private AudioClip sceneMusicClip;

    private void Start()
    {
        Debug.Log("void Start SceneMusic");
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMusic(sceneMusicClip);
        }
    }
}
