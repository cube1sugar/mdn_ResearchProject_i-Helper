using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Setting : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject settei;

    public Animator Log;
    public Animator onryou;
    public Animator oto;
    public Animator kyara;
    public Animator syuuryou;
    public Animator Popup;
    public Animator logpopup;
    public Animator characterview;

    public GameObject chatlog;
    

    public TMP_InputField InputField;

    public bool SetActive;

    public AudioSource aoudiovoice;


    public  Sprite sound1;
    public Sprite sound2;
    public Sprite sound3;
    public Sprite sound0;
    public Image image;

    public void SettingOpen()
    {
        if (SetActive)
        {
            SetActive = false;
            Log.SetBool("in", true);
            onryou.SetBool("in", true);
            oto.SetBool("in", true);
            kyara.SetBool("in", true);
            syuuryou.SetBool("in", true);
        }
        else
        {
            SetActive = true;
            Log.SetBool("in", false);
            onryou.SetBool("in", false);
            oto.SetBool ("in", false); 
            kyara.SetBool("in", false);
            syuuryou.SetBool("in", false);

        }
        
    }
    public void onryousetting()
    {
        if (aoudiovoice.volume != 0.9f)
        {
            
            aoudiovoice.volume += 0.3f;
            if (aoudiovoice.volume > 0.9f)
            {
                aoudiovoice.volume = 0.9f;
            }
            if (aoudiovoice.volume ==0.3f)
            {
                image.sprite = sound1;
            }
            else if (aoudiovoice.volume ==0.6f)
            {
                image.sprite= sound2;
            }
            else if (aoudiovoice.volume ==0.9f)
            {
                image.sprite= sound3;
            }
        }
        else
        {
            aoudiovoice.volume = 0;
            image.sprite = sound0;
        }
        

    }
    public void ChatLog()
    {
        logpopup.SetBool("yes", true);
    }
    public void ChatLogoff()
    {
        logpopup.SetBool("yes", false);
    }
    public void end()
    {
        Popup.SetBool("yes", true);
    }
    public void Character()
    {
        characterview.SetBool("yes", true);
    }
    public void Characteroff()
    {
        characterview.SetBool("yes", false);
    }
    public void InputFiel()
    {
        //InputField.text = "";
    }
    public void Endoff()
    {
        Popup.SetBool("yes", false);
    }
    public void EndOn()
    {
        Application.Quit();

    }
}
