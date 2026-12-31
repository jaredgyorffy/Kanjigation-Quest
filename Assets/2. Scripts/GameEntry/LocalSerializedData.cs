using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;

public static class LocalSerializedData
{
    const string fileName = "/LocalSerializedData.json";

    static public void WarnAboutNonDefaultSettings()
    {
        bool usingNonDefaultSettings = false;
        Data data = GetData();

        if (usingNonDefaultSettings)
        {
            Debug.LogWarning("You are using non-default local settings. Make sure to factor this into your assumptions if things aren't behaving as you expect.");
        }
    }

    static public void ResetToDefault()
    {
        Data data = CreateDefaultData();
        SaveData(data);
    }

    static public void SetTest(bool newValue)
    {
        Data data = GetData();
        data.test = newValue;
        SaveData(data);
    }

    static public bool GetTest()
    {
        Data data = GetData();
        return data.test;
    }

    static private Data GetData()
    {
        string filePath = Application.persistentDataPath + fileName;
        if (File.Exists(filePath))
        {
            return OpenFile(filePath);
        }
        else
        {
            CreateFile(filePath);
            return OpenFile(filePath);
        }
    }

    static private Data OpenFile(string filePath)
    {
        string fileText = File.ReadAllText(filePath);
        Data data = JsonConvert.DeserializeObject<Data>(fileText);
        return data;
    }

    static private void CreateFile(string filePath)
    {
        Data data = CreateDefaultData();
        string json = DataToJson(data);
        File.WriteAllText(filePath, json);
    }

    static private Data CreateDefaultData()
    {
        Data data = new Data();
        return data;
    }

    static private string DataToJson(Data data)
    {
        return JsonConvert.SerializeObject(data);
    }

    static private void SaveData(Data data)
    {
        string filePath = Application.persistentDataPath + fileName;
        WriteDataToFile(filePath, data);
    }

    static private void WriteDataToFile(string filePath, Data data)
    {
        string json = DataToJson(data);
        File.WriteAllText(filePath, json);
    }

    [Serializable]
    private class Data
    {
        public bool test;
    }
}
