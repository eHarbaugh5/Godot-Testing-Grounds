using Godot;
using System;

public partial class KevinMainMenu : MyMenu, ISettingsMenu
{
	[Export] public ColorRect Fade;
	//Export variables
	[ExportGroup("MenuGroup")]
	[Export] private Button StartGameButton, SettingsButton, QuitButton;
	[Export] private VBoxContainer MenuButtons;
	//[Export] private;
	[ExportSubgroup("Titles")]
	[Export] private Label Title, Subtitle;
	
	//for the settings group
	[ExportGroup("SettingsGroup")]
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
		Confirm
	}
	
	public MenuPage CurrentPage = MenuPage.Main;

	private String MyGameScene = "";
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		RandomNumberGenerator RNG = new RandomNumberGenerator();
		RNG.Randomize();
		
		SetupButtons();
		SetupGroups();
		((ISettingsMenu)this).SetupSettings();
		((ISettingsMenu)this).LoadSettings();
		((ISettingsMenu)this).ApplySettings();

		Fade.Color = Colors.Black;
		Fade.MouseFilter = MouseFilterEnum.Ignore;
		Fade.Show();
		Tween Intro = CreateTween();
		Intro.TweenProperty(Fade, "color:a", 0.0, 0.75).SetTrans(Tween.TransitionType.Sine);

		Intro.TweenCallback(new Callable(this, nameof(hidefade)));
		
		//SHow the group
		ShowGroup(MainGroup);
		CurrentPage = MenuPage.Main;
		StartGameButton.GrabFocus();
	}
	private void hidefade()
	{
		Fade.Hide();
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
	
	//To show a group. Before showing, hide any previously opened group
	public void ShowGroup(Control Group)
	{
		if (TransitionLocked)
		{
			return;
		}
		TransitionLocked = true;
		Godot.Collections.Array<Control> Groups = new Godot.Collections.Array<Control>{
			MainGroup,
			SettingsGroup,
			ConfirmGroup
		};
		foreach (Control Item in Groups)
		{
			if (Item == Group || Item == null)
			{
				continue;
			}

			if (Item.Visible)
			{
				Tween OldTween = CreateTween();
				OldTween.TweenProperty(Item, "modulate:a", 0.0, 0.15);
				OldTween.TweenCallback(new Callable(this,nameof(Item.Hide)));
				Item.Hide();
			}
		}
		//show with animation
		Group.Show();
		Group.Set("modulate:a", 0.0f);
		Group.Position += (new Vector2(Group.Position.X,12));

		Tween Tween = CreateTween();
		Tween.SetParallel(true);
		Tween.TweenProperty(Group, "modulate:a", 1.0, FadeTime).SetTrans(Tween.TransitionType.Sine);
		Tween.TweenProperty(Group, "position:y", Group.Position.Y - 12, FadeTime).SetTrans(Tween.TransitionType.Cubic);

		Tween.Chain().TweenCallback(Callable.From(() => TransitionLocked = false));
	}

	//Switch the page and return to the main menu
	public void SwitchPage(Control Group, MenuPage Page)
	{
		CurrentPage = Page;
		ShowGroup(Group);
	}

	public void OnStartGame()
	{
		GetTree().ChangeSceneToFile(MyGameScene);
	}
	public void ReturnToMain()
	{
		SwitchPage(MainGroup, MenuPage.Main);
		StartGameButton.GrabFocus();
		//PlaySFX("Back");
	}
	public void OnSettings()
	{
		SwitchPage(SettingsGroup, MenuPage.Settings);
		SettingsBackButton.GrabFocus();
		//PlaySFX("Select");
	}
	public void OnQuit()
	{
		ConfirmationAction = "Quit";
		ConfirmText.Text = "Refrain from Slumber?\nAre you certain you wish to leave?";
		SwitchPage(ConfirmGroup, MenuPage.Confirm);
		ConfirmNo.GrabFocus();
		//PlaySFX("Select");
	}

	public void FadeAndQuit()
	{
		Fade.Show();
		Tween Tween = CreateTween();
		Tween.TweenProperty(Fade, "color:a", 1.0, 0.8);
		Tween.TweenCallback(new Callable(this,nameof(GetQuit)));
		GetTree().Quit();
	}
	private void GetQuit()
	{
		GetTree().Quit();
	}
	public override void SetupButtons()
	{
		Godot.Collections.Array<Button> Buttons = new Godot.Collections.Array<Button>{
			StartGameButton,
			SettingsButton,
			QuitButton,
			SettingsBackButton,
			ConfirmYes,
			ConfirmNo,
			FullScreenCheck,
			VSyncCheck
		};

		foreach (Button Button in Buttons)
		{
			if (Button == null)
			{
				continue;
			}

			Button.MouseEntered += () => OnButtonHover(Button);
			Button.MouseExited += () => OnButtonHoverExit(Button);
			Button.FocusEntered += () => OnButtonFocus(Button);
			Button.FocusExited += () => OnButtonFocusExited(Button);
			Button.Pressed += () => OnButtonPressed(Button);
		}

		//Connect Button to respective functionality
		StartGameButton.Pressed += OnStartGame;
		SettingsButton.Pressed += OnSettings;
		QuitButton.Pressed += OnQuit;
		SettingsBackButton.Pressed += ReturnToMain;
		ConfirmYes.Pressed += ConfirmationYes;
		ConfirmNo.Pressed += ConfirmationNo;
	}

	public override void ConfirmationYes()
	{
		switch (ConfirmationAction)
		{
			case "Quit":
				FadeAndQuit();
				break;
		}
	}

	public override void ConfirmationNo()
	{
		ConfirmationAction = "";
		ReturnToMain();
	}
	public override void _UnhandledInput(InputEvent @event)
	{
		base._UnhandledInput(@event);
		if (@event.IsActionPressed("ui_cancel"))
		{
			if (CurrentPage == MenuPage.Main)
			{
				OnQuit();
			}
			else
			{
				ReturnToMain();
			}
			GetViewport().SetInputAsHandled();
		}
	}

	public override void _Notification(int what)
	{
		base._Notification(what);
		if (what == NotificationWMCloseRequest)
		{
			GetTree().Quit();
		}
	}
	public void StartTitleAnimation()
	{
		Title.PivotOffset = Title.Size / 20;
		Title.Set("modulate:a", 0.0f);

		Tween Tween = CreateTween();
		Tween.SetParallel(true);
		Tween.TweenProperty(Title, "modulate:a", 1.0f, 1.5f);
		Tween.TweenProperty(Title, "position:y", Title.Position.Y, 0.75f).From(Title.Position.Y+10);

		Tween Breathe = CreateTween();
		Breathe.SetLoops();
		Breathe.TweenProperty(Title, "modulate", Colors.White, 1f);
	}
}
