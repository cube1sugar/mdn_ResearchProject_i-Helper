using System.Collections;
using System.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

namespace VoicevoxBridge
{
    public class VOICEVOX : MonoBehaviour
    {
        [SerializeField] AudioSource audioSource = null;
        [SerializeField] string voicevoxEngineURL;
        [SerializeField] bool enableLog = false;

        VoicevoxPlayer player = null;

        void Awake()
        {
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            player = new VoicevoxPlayer(voicevoxEngineURL, audioSource);
            player.EnableLog = enableLog;
        }

        public async Task<Voice> CreateVoice(int speaker, string text, CancellationToken cancellationToken = default)
        {
            return await player.CreateVoice(speaker, text, cancellationToken);
        }

        public async Task Play(Voice voice, CancellationToken cancellationToken = default, bool autoReleaseVoice = true)
        {
            await player.Play(voice, cancellationToken, autoReleaseVoice);
        }

        //public async Task PlayOneShot(int speaker, string text, CancellationToken cancellationToken = default)
        //{
        //await player.PlayOneShot(speaker, text, cancellationToken);
        //}

        public async Task PlayVoice(int speaker, string text, float pitch, float intonationScale, float speed, CancellationToken cancellationToken = default)
        {
            StartCoroutine(GetVoiceClip(speaker, text, pitch, intonationScale, speed));
        }

        private IEnumerator GetVoiceClip(int speaker, string text, float pitch, float intonationScale, float speed)
        {
            // URLの構成
            string url = $"https://voicevox.su-shiki.com/su-shikiapis/を使用しているたkeyなどを取得して設定してください";

            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.WAV))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"Error fetching voice clip: {www.error}");
                }
                else
                {
                    // AudioClipを取得してAudioSourceに設定
                    AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
                    audioSource.clip = clip;
                    audioSource.Play();
                }
            }
        }

        void OnDestroy()
        {
            if (player != null) player.Dispose();
        }
    }
}
