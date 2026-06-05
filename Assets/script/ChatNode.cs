using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ChatNode : MonoBehaviour
{
    private ChatData chatData;
    [SerializeField] LayoutGroup layoutGroup;
    [SerializeField] Image chatBoard;
    [SerializeField] TMP_Text chatText;
    [SerializeField] Image chatIcon;
    [SerializeField] Sprite mineSprite;
    [SerializeField] Sprite othersSprite;
    [SerializeField] Sprite mineimageSprite;

    private RawImage rawImage; // RawImage‚©‚ç‰æ‘œ‚ðŽæ“¾
    private Image targetImage;

    public void Init(ChatData data)
    {
        chatData = data;
        chatText.text = chatData.body;
        if (chatData.roll == ChatRoll.MINE)
        {
            chatIcon.sprite = mineSprite;
            layoutGroup.childAlignment = TextAnchor.MiddleRight;
            chatBoard.color = new Color(0f, 1f, 0.1f);
            chatIcon.transform.SetSiblingIndex(1);
        }
        else if (chatData.roll == ChatRoll.OTHERS)
        {
            chatIcon.sprite = othersSprite;
            layoutGroup.childAlignment = TextAnchor.MiddleLeft;
            chatBoard.color = new Color(1f, 1f, 1f);
            chatIcon.transform.SetSiblingIndex(0);
        }
        else if (chatData.roll == ChatRoll.MINEIMAGE)
        {
            rawImage = GameObject.Find("setting ui/image/DesctopScreen").GetComponent<RawImage>();
            Texture2D texture = rawImage.texture as Texture2D;

            Sprite sprite = TextureToSprite(texture);

            chatIcon.sprite = sprite;
            layoutGroup.childAlignment = TextAnchor.MiddleRight;
            chatBoard.color = new Color(0f, 1f, 0.1f);
            chatIcon.transform.SetSiblingIndex(1);
        }
    }
    public void Init2(ChatData data)
    {
        chatData = data;
        
        if (chatData.roll == ChatRoll.MINEIMAGE)
        {
            rawImage = GameObject.Find("setting ui/image/DesctopScreen").GetComponent<RawImage>();
            Texture2D texture = rawImage.texture as Texture2D;

            Sprite sprite = TextureToSprite(texture);

            chatIcon.sprite = sprite;
            layoutGroup.childAlignment = TextAnchor.UpperCenter;
            chatIcon.transform.SetSiblingIndex(1);
        }
    }
    private Sprite TextureToSprite(Texture2D texture)
    {
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
    }
}