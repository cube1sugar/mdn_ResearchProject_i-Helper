using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName ="CharactorScript", menuName ="ScriptableObject/CharactorScript")]
public class characterscript : ScriptableObject
{
    public Charactor[] charactors;
}

[System.Serializable]
public class Charactor
{
    public int id;
    public string name;
    public Image icon;
    public string prompt;
    public GameObject prefab;
}