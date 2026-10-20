using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using System;
using Dino.Utility.Audio;
using UnityEngine.Rendering;
using AudioType = Dino.Utility.Audio.AudioType;
using NaughtyAttributes;

public class SettingsUI : UIWindow
{
    [Header("SettingsUI")]
    [SerializeField] private Slider _volumeSFXSlider;
    [SerializeField] private Slider _volumeMusicSlider;

    public override void Initialize()
    {
        base.Initialize();
        _volumeSFXSlider.onValueChanged.AddListener(OnVolumeSFXChanged);
        _volumeMusicSlider.onValueChanged.AddListener(OnVolumeMusicChanged);
    }

    private void OnVolumeSFXChanged(float volume)
    {
        Debug.Log($"Volume changed to: {volume}");
        AudioManager.Instance.UpdateAudioMixerGroupVolume(volume, AudioType.SFX);
    }
    
    private void OnVolumeMusicChanged(float volume)
    {
        Debug.Log($"Volume changed to: {volume}");
        AudioManager.Instance.UpdateAudioMixerGroupVolume(volume, AudioType.Music);
    }

    [Button("Test Show")]
    private void TestShow()
    {
        Show();
    }
    
    [Button("Test Hide")]
    private void TestHide()
    {
        Hide();
    }
}
