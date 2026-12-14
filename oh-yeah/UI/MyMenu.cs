using Godot;
using System;

public abstract partial class MyMenu : Control
{
	[ExportGroup("Music")] [Export] public AudioStreamPlayer MusicPlayer, AmbientPlayer;
	[ExportGroup("Control")]
	[Export] public Control MainGroup, ConfirmGroup;

	[ExportGroup("ConfirmGroup")] 
	[Export] public Label ConfirmText;
	[Export] public Button ConfirmYes, ConfirmNo;
	
	//Color for making the text look pretty
	public static readonly Color NewColor = new Color("8e2029"), HoverColor = new Color("e34b42"), NormalColor = new Color("#c5bcb7");

	public const float FadeTime = 0.45f;
	
	//for the confirm group
	public bool TransitionLocked = false;
	public String ConfirmationAction = "";
	
	//To play the menu music
	public void PlayMusic()
	{
		if (MusicPlayer.Stream != null)
		{
			MusicPlayer.Play();
		}
	}
	public void PlayAmbient()
	{
		if (AmbientPlayer.Stream != null)
		{
			AmbientPlayer.Play();
		}
	}
	
	//For making the buttons chill
    public void OnButtonHover(Button Button)
    {
        Button.GrabFocus();
        Tween Tween = CreateTween();
        Tween.TweenProperty(Button, "scale", new Vector2(1.085f,1.035f), 0.12).SetTrans(Tween.TransitionType.Back);
    }
    public void OnButtonHoverExit(Button Button)
    {
        Tween Tween = CreateTween();
        Tween.TweenProperty(Button, "scale",new Vector2(1.0f,1.0f),0.12).SetTrans(Tween.TransitionType.Back);
    }
    public void OnButtonFocus(Button Button)
    {
        Tween Tween = CreateTween();
        Tween.TweenProperty(Button, "scale", new Vector2(1.025f,1.025f), 0.12);
    }
    public void OnButtonFocusExited(Button Button)
    {
        Tween Tween = CreateTween();
        Tween.TweenProperty(Button, "scale", new Vector2(1.0f,1.0f), 0.12);
    }
    public void OnButtonPressed(Button Button)
    {
        Button.GrabFocus();
        Tween Tween = CreateTween();
        Tween.TweenProperty(Button, "scale", new Vector2(0.97f,0.97f), 0.05);
        Tween.TweenProperty(Button,"scale", Vector2.One, 0.12);
    }
    public StyleBoxFlat MakeButtonStyle(Color BGColor, Color BorderColor)
    {
        StyleBoxFlat Style = new StyleBoxFlat();

        Style.BgColor = BGColor;
        Style.BorderColor = BorderColor;

        Style.SetBorderWidthAll(1);
        Style.BorderWidthLeft = 3;

        Style.SetCornerRadiusAll(2);

        Style.ContentMarginLeft = 16;
        Style.ContentMarginRight = 16;
        Style.ContentMarginTop = 10;
        Style.ContentMarginBottom = 10;

        return Style;
    }
    public void StyleButton(Button Button)
    {
        if (Button == null)
        {
            return;
        }
        Button.AddThemeFontSizeOverride("FontSize",16);
        Button.AddThemeColorOverride(
            "FontColor",
            NormalColor);
        Button.AddThemeColorOverride(
            "FontHoverColor",
            HoverColor);
        Button.AddThemeColorOverride(
            "FontFocusColor",
            HoverColor);
        Button.AddThemeColorOverride(
            "FontPressedColor",
            Colors.White);

        Button.AddThemeStyleboxOverride(
            "Normal",
            MakeButtonStyle(
                new Color(0.025f, 0.018f,0.025f,0.72f),
                new Color("#4b3436")
            )
        );

        Button.AddThemeStyleboxOverride(
            "Hover",
            MakeButtonStyle(
                new Color(0.20f,0.025f,0.035f,0.94f),
                HoverColor
            )
        );
        Button.AddThemeStyleboxOverride(
            "Focus",
            MakeButtonStyle(
                new Color(0.20f,0.025f,0.035f,0.94f),
                HoverColor
            )
        );
        Button.AddThemeStyleboxOverride(
            "Pressed",
            MakeButtonStyle(
                new Color(0.32f,0.025f,0.035f,1.0f),
                new Color("#ff6b48")
            )
        );
    }
    
    //Need to be made so the buttons get stylized
    public abstract void SetupButtons();
    
    //Confirmation yes/no
    public abstract void ConfirmationYes();
    public abstract void ConfirmationNo();
}
