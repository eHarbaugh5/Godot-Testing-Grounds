using Godot;
using System;

public interface ISettingsMenu
{
	public Control SettingsGroup { get; set; }
	public HSlider MasterVolume{ get; set; }
	public HSlider MusicVolume{ get; set; }
	public HSlider SFXVolume { get; set; }
	public CheckButton FullScreenCheck { get; set; }
	public CheckButton VSyncCheck { get; set; }
	public Button SettingsBackButton { get; set; }
	public const string SavePath = "res://UI/SettingsMenu/";
	
	public Godot.Collections.Dictionary SettingsData { get; set; }

	//Should be called in ready to apply the settings
	public void ApplySettings()
	{
		MasterVolume.Value =  (double)SettingsData["Master"];
		MusicVolume.Value = (double)SettingsData["Music"];
		SFXVolume.Value = (double)SettingsData["SFX"];

		FullScreenCheck.ButtonPressed = (bool)SettingsData["Fullscreen"];
		VSyncCheck.ButtonPressed = (bool)SettingsData["VSync"];

		SetBusVolume("Master", (double)SettingsData["Master"]);
		SetBusVolume("Music", (double)SettingsData["Music"]);
		SetBusVolume("SFX", (double)SettingsData["SFX"]);
	}

	//Setting the volume
	public void SetBusVolume(String BusName, double Value)
	{
		int BusIndex = AudioServer.GetBusIndex(BusName);
		if (BusIndex < 0)
		{
			return;
		}

		if (Value <= 0.001)
		{
			AudioServer.SetBusMute(BusIndex, true);
		}
		else
		{
			AudioServer.SetBusMute(BusIndex, false);
			AudioServer.SetBusVolumeDb(BusIndex, Mathf.LinearToDb((float)Value));
			
		}
	}

	public void SaveSettings()
	{
		ConfigFile Config = new ConfigFile();

		foreach (string Key in SettingsData.Keys)
		{
			Config.SetValue(
				"Settings",
				Key,
				SettingsData[Key]
			);
		}

		Config.Save(SavePath);
	}
	public void LoadSettings()
	{
		ConfigFile Config = new ConfigFile();
		if(Config.Load(SavePath) != Error.Ok){return;}

		foreach (string Key in SettingsData.Keys)
		{
			SettingsData[Key] = Config.GetValue(
				"Settings",
				Key,
				SettingsData[Key]);
		}
	}
	public void OnFullscreenToggled(bool Enabled)
	{
		SettingsData["Fullscreen"] = Enabled;

		if (Enabled)
		{
			DisplayServer.WindowSetMode(
				DisplayServer.WindowMode.Fullscreen);
		}
		else
		{
			DisplayServer.WindowSetMode(
				DisplayServer.WindowMode.Windowed);
		}
		SaveSettings();
	}
	public void OnVSyncToggled(bool Enabled)
	{
		SettingsData["VSync"] = Enabled;
		if (Enabled)
		{
			DisplayServer.WindowSetVsyncMode(
				DisplayServer.VSyncMode.Enabled);
		}
		else
		{
			DisplayServer.WindowSetVsyncMode(
				DisplayServer.VSyncMode.Disabled);
		}
		SaveSettings();
	}
	public void OnMasterVolumeChanged(double Value)
	{
		SettingsData["Master"] = Value;
		SetBusVolume("Master", Value);
		SaveSettings();
	}
	public void OnMusicVolumeChanged(double Value)
	{
		SettingsData["Music"] = Value;
		SetBusVolume("Music", Value);
		SaveSettings();
	}
	public void OnSFXVolumeChanged(double Value)
	{
		SettingsData["SFX"] = Value;
		SetBusVolume("SFX", Value);
		SaveSettings();
	}

	public void SetupSettings()
	{
		MasterVolume.MinValue = 0;
		MasterVolume.MaxValue = 1;
		MasterVolume.Step = 0.1;

		MusicVolume.MinValue = 0;
		MusicVolume.MaxValue = 1;
		MusicVolume.Step = 0.05;

		SFXVolume.MinValue = 0;
		SFXVolume.MaxValue = 1;
		SFXVolume.Step = 0.05;

		MasterVolume.ValueChanged += OnMasterVolumeChanged;
		MusicVolume.ValueChanged += OnMusicVolumeChanged;
		SFXVolume.ValueChanged += OnSFXVolumeChanged;
		//Connect CheckButton to respective functionality
		FullScreenCheck.Toggled += OnFullscreenToggled;
		VSyncCheck.Toggled += OnVSyncToggled;
	}
}
