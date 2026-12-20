using UnityEngine;

// 効果音を鳴らすための共通クラス
public static class Sfx
{
    private static AudioSource source;

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        if (source == null)
        {
            var go = new GameObject("SfxPlayer");
            Object.DontDestroyOnLoad(go);
            source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f; // 2Dゲームなので、距離で音が小さくならないようにする
        }

        source.PlayOneShot(clip, volume);
    }
}