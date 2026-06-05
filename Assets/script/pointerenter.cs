using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class pointerenter : MonoBehaviour
{
    public Image sr;
    public Image on;
    private void Start()
    {
        sr = GetComponent<Image>();
    }
    // Start is called before the first frame update
    public void OnPointer()
    {
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1);
    }
    public void ExitPointer()
    {
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0.2f);
    }
    public void OnonPoint()
    {
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1);
        on.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1);

    }
    public void OnExitPoint()
    {
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0.2f);
        on.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0.2f);
    }
}
