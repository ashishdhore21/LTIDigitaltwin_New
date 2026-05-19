using UnityEngine;
using Newtonsoft.Json;
using System.Collections.Generic;

public class DataParser : MonoBehaviour
{
    [SerializeField]
    private DigitalTwinManager dtManager;

    [SerializeField]
    private OilAnalysisData _OilAnalysisData;

    [SerializeField]
    private EquipCondMonitoring _EquipCondMonitoring;

    [SerializeField]
    private CompDataManager _CompDataManager;

    [HideInInspector]
    public List<SampleData> sampleData;
    [HideInInspector]
    public List<EquipmentConditionParams> equipmentConditionParams;
    [HideInInspector]
    public List<OperatingParams> operatingParams;
    
    private void Awake()
    {
        dtManager.dataEvent.AddListener(DTData);
    }

    private void DTData()
    {
        string data = dtManager.DTMessage;
        if(data.Contains("SampleNumber"))
        {
            sampleData = JsonConvert.DeserializeObject<List<SampleData>>(data);
            _OilAnalysisData.UpdateData(sampleData[0]);
        }
        else
        {
            if (data.Contains("EquipmentCondParams"))
            {
                equipmentConditionParams = JsonConvert.DeserializeObject<List<EquipmentConditionParams>>(data);
                _EquipCondMonitoring.UpdateData(equipmentConditionParams[0]);
                _CompDataManager.UpdateDataEquipCond(equipmentConditionParams[0]);
            }
            else
            {
                operatingParams = JsonConvert.DeserializeObject<List<OperatingParams>>(data);
                _CompDataManager.UpdateDataOpPar(operatingParams[0]);
            }
        }
    }
}
