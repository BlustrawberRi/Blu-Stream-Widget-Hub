using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;


public partial class Chat : VBoxContainer
{
 	[Export] public PackedScene ChatBubbleReference;


	private List<ChatBubble> bubbles = new List<ChatBubble>();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
		Flush();
    }


	public async void CreateNewBubble(TwitchChatMessage message)
	{
		GD.Print("Chat bobble");
		ChatBubble bubble = ChatBubbleReference.Instantiate<ChatBubble>();
		bubbles.Add(bubble);
		bubble.SetBubble(message.User.Login, message.Text);

		bubble.Modulate = new Color(r:bubble.Modulate.R, g:bubble.Modulate.G, b: bubble.Modulate.B, a: 0);

		await DestroyOldBubbles();
		
		AddChild(bubble);
		bubble.Appear();
        
    }
	public async Task DestroyOldBubbles()
	{
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

		float chatSize = this.Size.Y;
		float oldBubblesHeight = GetAllBubblesHeight();
		GD.Print(chatSize + " / " + oldBubblesHeight);
		ChatBubble lastDeleted = null;
		while (oldBubblesHeight > chatSize)
		{
			var firstBubble = bubbles.FirstOrDefault<ChatBubble>();
			if (firstBubble == null) break;
			firstBubble.Disappear();
			lastDeleted = firstBubble;

			var firstSize = firstBubble.Size.Y;
			firstBubble.QueueFree();
			bubbles.Remove(firstBubble);
			oldBubblesHeight -= firstSize + GetThemeConstant("separation");
		}
		if (lastDeleted == null) return;
		await ToSignal(lastDeleted.AnimationPlayer, AnimationPlayer.SignalName.AnimationFinished);
	}

	public float GetAllBubblesHeight()
	{
		float bubbleHeight = 0;
		foreach (var b in bubbles)
		{
			bubbleHeight += b.Size.Y + GetThemeConstant("separation");
		}

		return bubbleHeight;
	}

	public void Flush()
	{
		foreach (var child in this.GetChildren())
		{
			child.QueueFree();
		}

		bubbles.ForEach(b => { b.QueueFree(); });
	}
}
