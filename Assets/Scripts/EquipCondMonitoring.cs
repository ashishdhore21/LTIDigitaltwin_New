using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EquipCondMonitoring : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI _Text;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void UpdateData(EquipmentConditionParams equipmentConditionParams_)
    {
        string data = "InboardXProbe" + "\t" + equipmentConditionParams_.InboardXProbe + "\n" +
                        "InboardYProbe" + "\t" + equipmentConditionParams_.InboardYProbe + "\n" +
                        "OutboardXProbe" + "\t" + equipmentConditionParams_.OutboardXProbe + "\n" +
                        "OutboardYProbe" + "\t" + equipmentConditionParams_.OutboardYProbe + "\n" +
                        "AxialDispProbe1" + "\t" + equipmentConditionParams_.AxialDispProbe1 + "\n" +
                        "AxialDispProbe2" + "\t" + equipmentConditionParams_.AxialDispProbe2 + "\n" +
                        "ThrustBRGActiveTemp" + "\t" + equipmentConditionParams_.ThrustBRGActiveTemp + "\n" +
                        "ThrustBRGNonActiveTemp" + "\t" + equipmentConditionParams_.ThrustBRGNonActiveTemp + "\n";

        _Text.text = data;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
