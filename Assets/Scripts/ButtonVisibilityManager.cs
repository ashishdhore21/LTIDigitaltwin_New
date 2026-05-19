using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonVisibilityManager : MonoBehaviour
{
    [SerializeField]
    List<GameObject> _Buttons = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void UpdateButton(GameObject button)
    {
        foreach (GameObject item in _Buttons)
        {
            if (item != button)
            {
                item.SetActive(!item.activeInHierarchy);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
