using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
public class AudioManager : MonoBehaviour
{   
    ObjectPool<AudioSource> audioPool;
    private void Awake() {
        audioPool = new ObjectPool<AudioSource>(
            CreateAudioSource, OnTakeFromBool, OnReturnedToPool, OnDestroyPoolObject, true, 3, 6
        );
    }
    AudioSource CreateAudioSource()
    {
        GameObject go = new GameObject("PooledSfxSource");
        go.transform.SetParent(transform);
        AudioSource source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        return source;
    }
    void OnTakeFromBool(AudioSource audioSource)
    {
        audioSource.gameObject.SetActive(true);
    }
    void OnReturnedToPool(AudioSource audioSource)
    {
        audioSource.Stop();
        audioSource.clip = null;
        audioSource.gameObject.SetActive(false);
    }

    void OnDestroyPoolObject(AudioSource audioSource)
    {
        Destroy(audioSource.gameObject);
    }
    public void HandleSfxChannel(SoundData sound)
    {   
        if (Time.timeScale == 0f) return;
        AudioSource source = audioPool.Get();
        source.clip = sound.clip;
        source.volume = sound.volume;
        source.pitch = Random.Range(sound.minPitch, sound.maxPitch);
        source.Play();
        //
        float delay = sound.clip.length / Mathf.Abs(source.pitch);
        StartCoroutine(ReleaseAfterPlay(source, delay, sound.sequentialSound));
    }
    IEnumerator ReleaseAfterPlay(AudioSource source, float delay, SoundData sound)
    {
        yield return new WaitForSeconds(delay);
        audioPool.Release(source);
        if (sound != null) HandleBirdSfx(sound);
    }
}
