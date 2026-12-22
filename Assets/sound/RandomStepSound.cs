using UnityEngine;

public class RandomStepSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip stepSound;

    public void PlayStep()
    {
        audioSource.pitch = Random.Range(0.85f, 1.15f);
        audioSource.PlayOneShot(stepSound);
    }
}
