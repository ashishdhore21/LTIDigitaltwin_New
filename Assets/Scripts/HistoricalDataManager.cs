using Meta.XR.MRUtilityKit;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System;

public class HistoricalDataManager : MonoBehaviour
{
    [SerializeField]
    private string url;

    [HideInInspector]
    public List<HoistoricalData> historicalData;

    [SerializeField]
    CompDataManager compDataManager;

    enum State
    {
        Play,
        Pause,
        None
    }

    [SerializeField]
    State state = State.None;

    string startDate;
    string endDate;

    private void Update()
    {
        switch (state)
        {
            case State.Play:
                compDataManager._startDate.options[0].text = "2024-08-09";
                compDataManager._endDate.options[0].text = "2024-08-09";
                OnPlayButtonClicked();
                state = State.None;
                break;
            case State.Pause:
                OnPauseButtonClicked();
                state = State.None;
                break;
            case State.None:

                break;
            default:
                break;
        }

        if(Input.GetKeyDown(KeyCode.H))
        {
            //url = url + "startdate="+"2024-08-09"+"T12:00:00.000"+"&"+"enddate="+"2024-08-09"+"T14:00:00.000";
            //StartCoroutine(GetRequest(url));
            OnPlayButtonClicked();
        }
    }

    private IEnumerator GetRequest(string uri)
    {
        using UnityWebRequest webRequest = UnityWebRequest.Get(uri);
        // Request and wait for the desired page.
        yield return webRequest.SendWebRequest();

        switch (webRequest.result)
        {
            case UnityWebRequest.Result.ConnectionError:
            case UnityWebRequest.Result.DataProcessingError:
                Debug.LogError(uri + ": Error: " + webRequest.error);
                break;
            case UnityWebRequest.Result.ProtocolError:
                Debug.LogError(uri + ": HTTP Error: " + webRequest.error);
                break;
            case UnityWebRequest.Result.Success:
                Debug.Log("Success");
                Debug.Log(webRequest.downloadHandler.text);
                List<HoistoricalData> historicalData = JsonConvert.DeserializeObject<List<HoistoricalData>>(webRequest.downloadHandler.text);
                StartCoroutine(compDataManager.UpdateHistoricalData(historicalData));
                break;
        }
    }

    public void OnPlayButtonClicked()
    {
        compDataManager._fetchingData.gameObject.SetActive(true);
        compDataManager._dataType = CompDataManager.DataType.Historical;
        string startDate = compDataManager._startDate.options[compDataManager._startDate.value].text;
        string endDate = compDataManager._endDate.options[compDataManager._endDate.value].text;

        //url = url + "startdate=" + startDate + "T12:00:00.000" + "&" + "enddate=" + endDate + "T14:00:00.000";
        Debug.Log("url : " + url);

        StartCoroutine(GetRequest(url));
        //url = url.Replace("startdate=" + startDate + "T12:00:00.000" + "&" + "enddate=" + endDate + "T14:00:00.000", string.Empty);
    }

    public void OnPauseButtonClicked()
    {
        compDataManager._fetchingData.gameObject.SetActive(false);
        compDataManager._dataType = CompDataManager.DataType.Live;
    }
}