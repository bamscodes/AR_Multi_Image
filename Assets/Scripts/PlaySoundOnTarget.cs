using UnityEngine;
using Vuforia;

public class PlaySoundOnTarget : MonoBehaviour
{
    private ObserverBehaviour observerBehaviour;
    private AudioSource audioSource;

    void Start()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();
        audioSource = GetComponentInChildren<AudioSource>();

        if (observerBehaviour)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }
    }

    void OnDestroy()
    {
        if (observerBehaviour)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }
}
