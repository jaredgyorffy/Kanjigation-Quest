using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Grammer
{
    public Grammer()
    {
    }
    public Grammer(string kana, string kanji, string explanation, string GUID)
    {
        this.Kana = kana;
        this.Kanji = kanji;
        this.Explanation = explanation;
        this.GUID = GUID;
    }
    [field: SerializeField] public string Kana;
    [field: SerializeField] public string Kanji;
    [field: SerializeField] public string Explanation;
    [field: SerializeField] public string GUID;
    [field: SerializeField] public List<GrammerExample> Examples;
}

[Serializable]
public class GrammerExample
{
    public string Question;
    public string Answer;
    public string Translation;
    public string Hint;
    public string GUID;
}