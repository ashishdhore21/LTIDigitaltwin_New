using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Oculus.Interaction;

public class CompDataManager : MonoBehaviour
{
    [SerializeField]
    GameObject _SuctionPanel;

    [SerializeField]
    GameObject _PowerDrawnPanel;

    [SerializeField]
    GameObject _DischargePressurePanel;

    [SerializeField]
    GameObject _ProbePanel;

    [SerializeField]
    TextMeshProUGUI _SuctionPressure;

    [SerializeField]
    TextMeshProUGUI _SuctionTemp;

    [SerializeField]
    TextMeshProUGUI _PowerDrawn;

    [SerializeField]
    TextMeshProUGUI _DischargePressure;

    [SerializeField]
    TextMeshProUGUI _InboardX;

    [SerializeField]
    TextMeshProUGUI _InboardY;

    [SerializeField]
    TextMeshProUGUI _OutboardX;

    [SerializeField]
    TextMeshProUGUI _OutboardY;

    [SerializeField]
    private InteractableUnityEventWrapper suctionInteraction;

    [SerializeField]
    private InteractableUnityEventWrapper pressureInteraction;

    public enum DataType
    {
        None,
        Historical,
        Live
    }

    public DataType _dataType = DataType.None;

    [SerializeField]
    public TMP_Dropdown _startDate;

    [SerializeField]
    public TMP_Dropdown _endDate;

    [SerializeField]
    float timeInterval = 1f;

    [SerializeField]
    public TextMeshProUGUI _timeStamp;

    [SerializeField]
    public TextMeshProUGUI _fetchingData;

    // Start is called before the first frame update
    void Start()
    {
        _fetchingData.gameObject.SetActive(false);
    }

    public void SuctionInteraction()
    {
        suctionInteraction.WhenSelect.Invoke();
    }

    public void PressureInteraction()
    {
        pressureInteraction.WhenSelect.Invoke();
    }

    public void OnSuctionButtonClicked()
    {
        _SuctionPanel.SetActive(!_SuctionPanel.activeInHierarchy);
    }

    public void OnPowerDrawnButtonClicked()
    {
        _PowerDrawnPanel.SetActive(!_PowerDrawnPanel.activeInHierarchy);
    }

    public void OnDischargePressureButtonClicked()
    {
        _DischargePressurePanel.SetActive(!_DischargePressurePanel.activeInHierarchy);
    }

    public void OnProbeButtonClicked()
    {
        _ProbePanel.SetActive(!_ProbePanel.activeInHierarchy);
    }

    public void UpdateDataOpPar(OperatingParams operatingParams)
    {
        if (operatingParams == null)
            return;

        if (_dataType == DataType.Live)
        {
            _SuctionPressure.text = "Suction Pressure : " + operatingParams.SuctionPressure;
            _SuctionTemp.text = "Suction Temp : " + operatingParams.SuctionTemperature;
            _PowerDrawn.text = "Power Drawn : " + operatingParams.PowerDrawn;
            _DischargePressure.text = "Discharge Pressure : " + operatingParams.DischargePressure;
        }
    }

    public void UpdateDataEquipCond(EquipmentConditionParams equipmentConditionParams)
    {
        if (equipmentConditionParams == null)
            return;

        if (_dataType == DataType.Live)
        {
            _InboardX.text = "Inboard X : " + equipmentConditionParams.InboardXProbe;
            _InboardY.text = "Inboard Y : " + equipmentConditionParams.InboardYProbe;
            _OutboardX.text = "Outboard Y : " + equipmentConditionParams.OutboardXProbe;
            _OutboardY.text = "Outboard Y : " + equipmentConditionParams.OutboardYProbe;
        }
    }

    public IEnumerator UpdateHistoricalData(List<HoistoricalData> hoistoricalData)
    {
        _fetchingData.gameObject.SetActive(false);
        foreach (HoistoricalData item in hoistoricalData)
        {
            if (_dataType == DataType.Historical)
            {
                _SuctionPressure.text = "Suction Pressure : " + item.suctionpressure;
                _SuctionTemp.text = "Suction Temp : " + item.suctiontemperature;
                _PowerDrawn.text = "Power Drawn : " + item.powerdrawn;
                _DischargePressure.text = "Discharge Pressure : " + item.dischargepressure;

                _InboardX.text = "Inboard X : " + item.inboardxprobe;
                _InboardY.text = "Inboard Y : " + item.inboardyprobe;
                _OutboardX.text = "Outboard Y : " + item.outboardxprobe;
                _OutboardY.text = "Outboard Y : " + item.outboardyprobe;

                _timeStamp.text = "Timestamp :" + item.timestamp;

                Debug.Log("timestamp " + item.timestamp);

                yield return new WaitForSeconds(timeInterval);
            }
        }
    }
}