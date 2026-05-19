using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OilAnalysisData : MonoBehaviour
{
    [SerializeField]
    DataParser _Parser;

    [SerializeField]
    TextMeshProUGUI _Text;

    // Start is called before the first frame update
    void Start()
    {
       
    }

    public void UpdateData(SampleData sampleData_)
    {
        string data = "ViscosityAt40deg"+ "\t" + sampleData_.ViscosityAt40deg + "\n" +
                       "ViscosityAt100deg"+ "\t" + sampleData_.ViscosityAt100deg + "\n" +
                       "IronContaminan"+ "\t" + sampleData_.IronContaminantPPM;

        _Text.text = data;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}