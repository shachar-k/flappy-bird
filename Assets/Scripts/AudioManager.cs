using UnityEngine;

public class AudioManager : MonoBehaviour
{
    #region DataMembers
    [SerializeField]
    public AudioClip jumpAudio;
    [SerializeField]
    public AudioClip DeathAudio;
    #endregion

    #region Properties

    private AudioSource AudioSource { get; set; }
    private float StartTime { get; set; } = 0;
    private float EndTime { get; set; } = 0;
    private bool HasPlayedAudio { get; set; } = false;
    private AudioClip CurrentAudioClip { get; set; }

    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.AudioSource = this.GetComponent<AudioSource>();
    }

    public void PlayOnce(AudioClip audioClip, float endTime= 0.2f)
    {
        if (this.CurrentAudioClip != audioClip || this.StartTime == 0)
        {
            Debug.Log($"Playing audio clip: {audioClip.name}");
            this.CurrentAudioClip = audioClip;
            this.StartTime = Time.time;
            this.EndTime = endTime;
            this.HasPlayedAudio = true; 
            this.AudioSource.PlayOneShot(audioClip);
        }
        else if (Time.time - this.StartTime > this.EndTime)
        {
            this.EndTime = 0;
            this.StartTime = 0;
            this.HasPlayedAudio = false;
        }
    }
}
