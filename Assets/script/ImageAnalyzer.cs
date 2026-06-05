using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using UnityEngine.UI;
using TMPro;
using Cysharp.Threading.Tasks; // UniTaskの使用
using VoicevoxBridge;

public class ImageAnalyzer : MonoBehaviour
{
    [SerializeField] private string openAI_APIKey;
    [SerializeField, TextArea(3, 10)] private string userPrompt = "この絵には何が写っていますか?";//プロンプトを入力
    //[SerializeField] private Text descriptionStateText; // 解析中かどうかの状態を表示
    //[SerializeField] private TMP_Text descriptionText; // 結果を表示
    private const string OPENAI_API_URL = "https://api.openai.com/v1/chat/completions";

    [SerializeField] private TMP_InputField inputfield;

    [SerializeField] GameObject chatNodePrefab;
    [SerializeField] GameObject Content;
    [SerializeField] GameObject rawimage;


    [SerializeField] VOICEVOX voicevox;
    [SerializeField] ChatSystem chatSystem;


    public async UniTask AnalyzeImageAsync(string base64Image)
    {
        userPrompt = inputfield.text+"なお、画像が逆さまになっていることは無視し、画像が逆さまなことに対して言及してはいけません。この質問をしているのはインターネットに詳しくない老人です。200文字以内で分かるように質問してください。" ;
        await GetImageDescriptionAsync(base64Image);
    }

    private async UniTask GetImageDescriptionAsync(string base64Image)
    {
        var requestBody = new
        {
            model = "gpt-4o",
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new List<object>
                    {
                        new { type = "text", text = userPrompt },
                        new { type = "image_url", image_url = new { url = $"data:image/jpeg;base64,{base64Image}" } }
                    }
                }
            },
            max_tokens = 300
        };

        string json = JsonConvert.SerializeObject(requestBody);

        using (UnityWebRequest www = UnityWebRequest.PostWwwForm(OPENAI_API_URL, " "))
        {
            www.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
            www.uploadHandler.contentType = "application/json";
            www.SetRequestHeader("Authorization", $"Bearer {openAI_APIKey}");
            www.SetRequestHeader("Content-Type", "application/json");

            //descriptionStateText.text = "解析中...";

            await www.SendWebRequest().ToUniTask();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Error: {www.error}\nResponse: {www.downloadHandler.text}");
                //descriptionStateText.text = "解析エラー"; 解析表示用
            }
            else
            {
                OpenAIResponse response = JsonConvert.DeserializeObject<OpenAIResponse>(www.downloadHandler.text);
                string description = response.choices[0].message.content;

                Debug.Log(description);

                chatSystem.id++;
                ChatData data = new ChatData(chatSystem.id, ChatRoll.OTHERS, description);

                Instantiate<GameObject>(rawimage, Content.transform, false);

                var chatNode = Instantiate<GameObject>(chatNodePrefab, Content.transform, false);
                chatNode.GetComponent<ChatNode>().Init(data);
                voice(description);

                //descriptionText.text = description;  ##デバッグ用

                //descriptionStateText.text = "解析終了";解析表示用
            }
        }
    }

    [Serializable]
    private class OpenAIResponse
    {
        public Choice[] choices;

        [Serializable]
        public class Choice
        {
            public Message message;
        }

        [Serializable]
        public class Message
        {
            public string content;
        }
    }

    async void voice(string text)
    {
        int speaker = 4; // ???????? ???????
        await voicevox.PlayVoice(speaker, text, 0f, 1f, 1f);
        Debug.Log("ボイス再生終了");
    }
}

