using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager instance;

    [SerializeField] private List<AudioClip> sfx;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private float pitchOffset;
    
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        sfxSource = GetComponent<AudioSource>();
    }

    public void playSFX(int index)
    {
        sfxSource.pitch = 1 - Random.Range(pitchOffset*-1, pitchOffset);
        sfxSource.PlayOneShot(sfx[index]);
    }
}
