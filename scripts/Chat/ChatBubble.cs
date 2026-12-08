using Godot;
using System;

 [Tool]
public partial class ChatBubble : MarginContainer
{
	[Export] public String ChatterName
    {
		set
		{
			_chatterName = value;
			SetChatterName(value);
		}
		get => _chatterName;
    }
	[Export] public String ChatterMessage
	{
		set
		{
			_chatterMessage = value;
			SetMessageText(value);
		}
		get => _chatterMessage;
	}
	[Export] public Color ChatterColor
    {
		set
		{
			_chatterColor = value;
			SetChatterColor(value);
		}
		get => _chatterColor;
	}

	
	[Export] RichTextLabel ChatterNameLabel;
	[Export] RichTextLabel ChatterMessageLabel;

	[Export] public AnimationPlayer AnimationPlayer;

	private string _chatterName;
	private string _chatterMessage;
	public Color _chatterColor;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		SetBubble(ChatterName, ChatterMessage, ChatterColor);
		SetChatterColor(ChatterColor);
	}

	public void SetBubble(String name, String message, Color color)
	{
		ChatterName = name;
		ChatterMessage = message;
		ChatterColor = color;
	}
	public void SetMessageText(String message)
	{
		if (ChatterMessageLabel == null) return;

		ChatterMessageLabel.Text = message;
	}

	public void SetChatterName(String name)
	{
		if (ChatterNameLabel == null) return;

		ChatterNameLabel.Text = name;
		Name = "Bubble " + name;
	}

	public void SetChatterColor(Color color)
    {
		if (ChatterNameLabel == null) return;

		ChatterNameLabel.AddThemeColorOverride("default_color", color);
	}

	public void Appear()
	{
		AnimationPlayer.Play("cloud_on");
	}

	public void Disappear()
	{
		AnimationPlayer.Play("cloud_off");

	}
}
