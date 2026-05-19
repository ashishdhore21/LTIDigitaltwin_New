using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    [SerializeField]
    private DigitalTwinManager dtManager;

    [SerializeField]
    List<GameObject> UIScreens;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < UIScreens.Count; i++)
        {
            UIScreens[i].SetActive(false);
        }
        dtManager.dataEvent.AddListener(DTData);
    }

    private void DTData()
    {
        StartCoroutine(EnableScreens());
    }

    IEnumerator EnableScreens()
    {
        yield return new WaitForSeconds(2f);
        for (int i = 0; i < UIScreens.Count; i++)
        {
            UIScreens[i].SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
