using Godot;
using System;

public partial class KevinMainMenu : MyMenu, ISettingsMenu
{
	//Export variables
	[ExportGroup("MenuGroup")]
	[Export] private Button StartGameButton, SettingsButton, QuitButton;
	[Export] private VBoxContainer MenuButtons;
	[ExportSubgroup("Titles")]
	[Export] private Label Title, Subtitle;
	
	//for the settings group
	//public Control SettingsGroup (get => [Export]);
	[Export]public CheckButton FullScreenCheck { get; set; }
	[Export]public CheckButton VSyncCheck { get; set; }
	[Export] public HSlider MasterVolume { get; set; }
	[Export] public HSlider MusicVolume { get; set; }
	[Export] public HSlider SFXVolume { get; set; }
	[Export] public Button SettingsBackButton { get; set; }
	[Export] public Control SettingsGroup { get; set; }
	
	public Godot.Collections.Dictionary SettingsData { get => new Godot.Collections.Dictionary
	{
		{"Master" , 1.0 },
		{"Music",0.8},
		{"SFX",1.0},
		{"Fullscreen",true},
		{"VSync",true}
	}; set; }

	public enum MenuPage
	{
		Main,
		Settings,
		Instructions,
		Credits,
		Confirm
	}
	
	public MenuPage CurrentPage = MenuPage.Main;

	private String MyGameScene = "";
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		RandomNumberGenerator RNG = new RandomNumberGenerator();
		RNG.Randomize();
		
	}

	public void SetupGroups()
	{
		Godot.Collections.Array<Control> Groups = new Godot.Collections.Array<Control>{
			MainGroup,
			SettingsGroup,
			ConfirmGroup
		};
		foreach (Control Group in Groups)
		{
			if (Group == null)
			{
				continue;
			}
			Group.Hide();
			Group.Set("modulate:a", 0.0f);
			Group.MouseFilter = MouseFilterEnum.Pass;
		}
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public override void SetupButtons()
	{
		throw new NotImplementedException();
	}

	public override void ConfirmationNo()
	{
		throw new NotImplementedException();
	}

	public override void ConfirmationYes()
	{
		
	}
}
