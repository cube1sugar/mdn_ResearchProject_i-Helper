using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
public class ChatSystem : MonoBehaviour
{
    [NonSerialized]
    public int id = 0;
    [SerializeField] GameObject chatInputField;
    [SerializeField] GameObject chatNodePrefab;
    [SerializeField] GameObject chatNodePrefab2;

    [SerializeField] GameObject content;
    void Start()
    {
    }
    public void OnClickMineButton()
    {
        CreateChatNode(ChatRoll.MINE);
    }
    public void OnClickMineImageButton()
    {
        CreateChatNode(ChatRoll.MINE);
        Invoke("CallCreateChatNode2", 0.5f);
    }
    private void CallCreateChatNode2()
    {
        CreateChatNode2(ChatRoll.MINEIMAGE);
    }
    public void OnClickOthersButton()
    {
        CreateChatNode(ChatRoll.OTHERS);
    }
    private void CreateChatNode(ChatRoll roll)
    {
        id++;
        string str = chatInputField.GetComponent<TMP_InputField>().text;
        chatInputField.GetComponent<TMP_InputField>().text = "";
        ChatData data = new ChatData(id, roll, str);
        // ***** 開始 *****
        var chatNode = Instantiate<GameObject>(chatNodePrefab, content.transform, false);
        chatNode.GetComponent<ChatNode>().Init(data);
        // ***** 終了 *****
    }
    private void CreateChatNode2(ChatRoll roll)
    {
        id++;
        string str = chatInputField.GetComponent<TMP_InputField>().text;
        chatInputField.GetComponent<TMP_InputField>().text = "";
        ChatData data = new ChatData(id, roll, str);
        // ***** 開始 *****
        var chatNode = Instantiate<GameObject>(chatNodePrefab2, content.transform, false);
        chatNode.GetComponent<ChatNode>().Init2(data);
        // ***** 終了 *****
    }
}
public enum ChatRoll
{
    MINE,
    OTHERS,
    MINEIMAGE,
}
public class ChatData
{
    public int id;
    public ChatRoll roll;
    public string body;
    public ChatData(int id, ChatRoll roll, string body)
    {
        this.id = id;
        this.roll = roll;
        this.body = body;
    }
}