using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompressorStn : MonoBehaviour
{
    [SerializeField]
    GameObject _UIElements;

    // Start is called before the first frame update
    void Start()
    {
        _UIElements.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnAnimationFinished()
    {
        _UIElements.SetActive(true);
    }
}
