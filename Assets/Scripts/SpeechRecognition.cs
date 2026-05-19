using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HuggingFace.API;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class SpeechRecognition : MonoBehaviour
{
    //[SerializeField]
    //private Button startButton;
    //[SerializeField]
    //private Button stopButton;
    [SerializeField]
    private TextMeshProUGUI text;

    private AudioClip clip;
    private byte[] bytes;
    private bool recording;

    [SerializeField]
    UnityEvent compressorOpenEvent;

    [SerializeField]
    UnityEvent compressorCloseEvent;

    [SerializeField]
    GameObject _Glow;

    [SerializeField]
    private CompDataManager compDataManager;

    private void Start()
    {
        //if(startButton != null)
            //startButton.onClick.AddListener(StartRecording);
        //if (stopButton != null)
            //stopButton.onClick.AddListener(StopRecording);

        if(_Glow != null)
           _Glow.SetActive(false);
    }

    private void Update()
    {
        if (recording && Microphone.GetPosition(null) >= clip.samples)
        {
            StopRecording();
        }

        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            StartRecording();
            text.text = "Listening...";
            Debug.Log("A button down");
        }

        if (OVRInput.GetUp(OVRInput.Button.One))
        {
            StopRecording();
            Debug.Log("A button up");
        }

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.A))
        {
            StartRecording();
            text.text = "Listening...";
            Debug.Log("A button down");
        }

        if (Input.GetKeyUp(KeyCode.A))
        {
            StopRecording();
            Debug.Log("A button up");
        }
#endif
    }

    private void StartRecording()
    {
        clip = Microphone.Start(null, false, 10, 44100);
        recording = true;
        if (_Glow != null)
        {
            if(!_Glow.activeInHierarchy)
                _Glow.SetActive(true);
        }
    }

    private void StopRecording()
    {
        var position = Microphone.GetPosition(null);
        Microphone.End(null);
        var samples = new float[position * clip.channels];
        clip.GetData(samples, 0);
        bytes = EncodeAsWAV(samples, clip.frequency, clip.channels);
        recording = false;
        SendRecording();
        if (_Glow != null)
        {
            if (_Glow.activeInHierarchy)
                _Glow.SetActive(false);
        }
    }

    private void SendRecording()
    {
        HuggingFaceAPI.AutomaticSpeechRecognition(bytes, response => {
            text.color = Color.white;
            text.text = response;
            ValidateData(response.ToLower());
        }, error => {
            //text.color = Color.red;
            //text.text = error;
            Debug.LogError(error);
        });
    }

    void ValidateData(string response_)
    {
        if (response_.Contains("open"))
        {
            if (compressorOpenEvent != null)
            {
                compressorOpenEvent.Invoke();
                text.text = "Press A button.";
            }
        }else if (response_.Contains("close"))
        {
            if (compressorCloseEvent != null)
            {
                compressorCloseEvent.Invoke();
                text.text = "Press A button.";
            }
        }else if(response_.Contains("suction") || response_.Contains("section"))
        {
            compDataManager.SuctionInteraction();
        }else if(response_.Contains("pressure") || response_.Contains("precher") || response_.Contains("pre"))
        {
            compDataManager.PressureInteraction();
        }
    }

    private byte[] EncodeAsWAV(float[] samples, int frequency, int channels)
    {
        using (var memoryStream = new MemoryStream(44 + samples.Length * 2))
        {
            using (var writer = new BinaryWriter(memoryStream))
            {
                writer.Write("RIFF".ToCharArray());
                writer.Write(36 + samples.Length * 2);
                writer.Write("WAVE".ToCharArray());
                writer.Write("fmt ".ToCharArray());
                writer.Write(16);
                writer.Write((ushort)1);
                writer.Write((ushort)channels);
                writer.Write(frequency);
                writer.Write(frequency * channels * 2);
                writer.Write((ushort)(channels * 2));
                writer.Write((ushort)16);
                writer.Write("data".ToCharArray());
                writer.Write(samples.Length * 2);

                foreach (var sample in samples)
                {
                    writer.Write((short)(sample * short.MaxValue));
                }
            }
            return memoryStream.ToArray();
        }
    }
}