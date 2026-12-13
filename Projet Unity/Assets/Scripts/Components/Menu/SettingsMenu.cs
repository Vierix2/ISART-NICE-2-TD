using UnityEngine;
using TMPro;
using UnityEngine.Audio;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Dropdown ResSel;
    [SerializeField] private TMP_Dropdown toggleFull;
    private List<Resolution> resolutions = new List<Resolution>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BuildResolutionDropDown();

        volumeSlider.onValueChanged.AddListener(SetVolume);

        ResSel.onValueChanged.AddListener(SetResolution);

        LoadSettings();
    }
    void BuildResolutionDropDown()
    {
        resolutions.Clear();
        List<string> options = new List<string>();
        foreach (Resolution res in Screen.resolutions)
        {
            if (resolutions.Exists(r => r.width == res.width && r.height == res.height)) continue;
            resolutions.Add(res);
            options.Add(res.width + "x" + res.height);
        }
        ResSel.ClearOptions();
        ResSel.AddOptions(options);
    }
    public void SetResolution(int index)
    {
        Resolution res = resolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
        ResSel.value = index;
        Screen.fullScreen = true;
        PlayerPrefs.SetInt("resolution", index);
    }
    public void SetVolume(float value)
    {
        mixer.SetFloat("Volume", value);
        volumeSlider.value = value;
        PlayerPrefs.SetFloat("Volume", value);
    }
    public void LoadSettings()
    {
        float volume = PlayerPrefs.GetFloat("Volume");
        SetVolume(volume);

        int resolutionIndex = PlayerPrefs.GetInt("resolution");

        SetResolution(resolutionIndex);
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
