using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Grammer : IWord
{
    public Grammer()
    {
    }
    public Grammer(string kana, string kanji, string meaning, string GUID)
    {
        this.kana = kana;
        this.kanji = kanji;
        this.meaningFull = meaning;
        this.meaning = new List<string>();
        this.meaning.Add(meaning);
        this.guid = GUID;
    }
    public WordType WordType => WordType.Grammer;
    public string Kana => kana;
    [SerializeField] private string kana;
    public string Kanji => kanji;
    [SerializeField] private string kanji;
    public List<string> Meaning => this.meaning;
    [SerializeField] private List<string> meaning;
    public string MeaningFull => meaningFull;
    [SerializeField] private string meaningFull;
    public string GUID => guid;
    [SerializeField] private string guid;
    public List<GrammerExample> Examples;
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