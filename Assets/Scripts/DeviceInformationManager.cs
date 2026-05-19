using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class DeviceInformationManager : MonoBehaviour
{
    [SerializeField]
    private List<CategoryOne> deviceData;
    [SerializeField]
    private string url;

    [SerializeField]
    TextMeshProUGUI text_1;

    [SerializeField]
    TextMeshProUGUI text_2;

    [SerializeField]
    TextMeshProUGUI text_3;

    [SerializeField]
    TextMeshProUGUI text_4;

    private void Awake()
    {
        StartCoroutine(GetStaticData());
    }

    private IEnumerator GetStaticData()
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError("Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError("HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    Debug.Log("Received: " + webRequest.downloadHandler.text);
                    deviceData = JsonConvert.DeserializeObject<List<CategoryOne>>(webRequest.downloadHandler.text);
                    SetUIText();
                    break;
            }
        }
    }

    void SetUIText()
    {
        text_1.text = "ID: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[0].Id + "\n" +
                      "Code: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[0].Code + "\n" +
                      "Category: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[0].Category + "\n" +
                      "Type: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[0].Type + "\n" +
                      "Description: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[0].Description;

        text_2.text = "ID: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[1].Id + "\n" +
                      "Code: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[1].Code + "\n" +
                      "Category: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[1].Category + "\n" +
                      "Type: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[1].Type + "\n" +
                      "Description: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[1].Description;

        text_3.text = "ID: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[2].Id + "\n" +
                      "Code: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[2].Code + "\n" +
                      "Category: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[2].Category + "\n" +
                      "Type: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[2].Type + "\n" +
                      "Description: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[2].Description;

        text_4.text = "ID: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[3].Id + "\n" +
                      "Code: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[3].Code + "\n" +
                      "Category: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[3].Category + "\n" +
                      "Type: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[3].Type + "\n" +
                      "Description: " + "\t" + deviceData[0].children[0].children[0].children[0].children[0].children[3].Description;
    }
}

[Serializable]
public class CategoryOne
{
    public string Id;
    public string Code;
    public string Description;
    public CategoryTwo[] children;
}

[Serializable]
public class CategoryTwo
{
    public string Id;
    public string Code;
    public string Category;
    public string Description;
    public CategoryThree[] children;
}

[Serializable]
public class CategoryThree
{
    public string Id;
    public string Code;
    public string Category;
    public string Description;
    public CategoryFour[] children;
}

[Serializable]
public class CategoryFour
{
    public string Id;
    public string Code;
    public string Category;
    public string Description;
    public CategoryFive[] children;
}

[Serializable]
public class CategoryFive
{
    public string Id;
    public string Code;
    public string Category;
    public string Description;
    public DeviceData[] children;
}

[Serializable]
public class DeviceData
{
    public string Id;
    public string Code;
    public string Category;
    public string Type;
    public string Description;
}