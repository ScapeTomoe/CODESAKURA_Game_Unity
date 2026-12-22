using System.Collections;
using UnityEngine;

// BGMを流す。ループして、頼まれたらフェードアウトする
[RequireComponent(typeof(AudioSource))]
public class BgmPlayer : MonoBehaviour
{
    [SerializeField] private AudioClip bgm;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f; // 2Dの音(位置に関係なく聞こえる)
    }

    private void Start()
    {
        if (bgm == null) return;

        source.clip = bgm;
        source.volume = volume;
        source.Play();
    }

    // 指定した秒数で小さくして、止める
    public void FadeOut(float seconds)
    {
        if (seconds <= 0f)
        {
            source.Stop();
            return;
        }
        StartCoroutine(FadeOutRoutine(seconds));
    }

    private IEnumerator FadeOutRoutine(float seconds)
    {
        float startVolume = source.volume;
        float t = 0f;

        while (t < seconds)
        {
            t += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, 0f, t / seconds);
            yield return null;
        }
        source.Stop();
    }
}