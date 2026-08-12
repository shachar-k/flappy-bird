using UnityEngine;

public class AudioManager : MonoBehaviour
{
    #region DataMembers
    [SerializeField]
    public AudioClip jumpAudio;
    [SerializeField]
    public AudioClip DeathAudio;
    [SerializeField]
    public AudioClip BackgroundAudio;
    #endregion

    #region Properties

    private AudioSource MainAudioSource { get; set; }
    private float StartTime { get; set; } = 0;
    private float EndTime { get; set; } = 0;
    private AudioClip CurrentAudioClip { get; set; }

    private bool IsBackgroundPlaying { get; set; } = false;

    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.MainAudioSource = this.GetComponent<AudioSource>();
        this.PlayBackground();
    }

    public void PlayOnce(AudioClip audioClip, float endTime= 0.2f)
    {
        if (this.CurrentAudioClip != audioClip || this.StartTime == 0)
        {
            Debug.Log($"Playing audio clip: {audioClip.name}");
            this.CurrentAudioClip = audioClip;
            this.StartTime = Time.time;
            this.EndTime = endTime;
            this.MainAudioSource.PlayOneShot(audioClip);
        }
        else if (Time.time - this.StartTime > this.EndTime)
        {
            this.EndTime = 0;
            this.StartTime = 0;
            this.CurrentAudioClip = null;
        }
    }

    public void PlayBackground()
    {
        Debug.Log($"Playing background audio clip: {this.BackgroundAudio.name}");
        if (!this.IsBackgroundPlaying)
        {
            AudioSource subAudioSource = gameObject.AddComponent<AudioSource>();
            subAudioSource.clip = this.BackgroundAudio;
            subAudioSource.loop = true;
            subAudioSource.Play();
            this.IsBackgroundPlaying = true;
        }
    }
}
