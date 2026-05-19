using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject roof;
    [SerializeField]
    private GameObject[] compressorButtons;

    private bool isRoofOpen = false;

    public void OpenCloseRoof()
    {
        if(!isRoofOpen)
        {
            roof.SetActive(false);
            isRoofOpen = true;
            EnableDisableButtons(true);
        }else
        {
            roof.SetActive(true);
            isRoofOpen = false;
            EnableDisableButtons(false);
        }
    }

    private void EnableDisableButtons(bool flag)
    {
        foreach(GameObject go in compressorButtons)
        {
            go.SetActive(flag);
        }
    }
}
