using Godot;
using System.Collections.Generic;
using System.Linq;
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
		bubble.SetBubble(message.User.Login, message.Text, new Color(message.User.Color));

		bubble.Modulate = new Color(r:bubble.Modulate.R, g:bubble.Modulate.G, b: bubble.Modulate.B, a: 0);
		AddChild(bubble);
		bubbles.Add(bubble);
		bubble.Appear();

		DestroyOldBubbles();
    }
	public async Task DestroyOldBubbles()
	{
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

		float chatSize = this.Size.Y;
		List<ChatBubble> _deletedBubbles = new();

		GD.Print(chatSize + " / " + GetAllBubblesHeight());

		while (GetAllBubblesHeight() > chatSize)
		{
			var firstBubble = bubbles.FirstOrDefault<ChatBubble>();
			if (firstBubble == null)
				break;
			bubbles.Remove(firstBubble);
			_deletedBubbles.Add(firstBubble);
			firstBubble.Disappear();
		}
		
		foreach (var del in _deletedBubbles)
		{
			await ToSignal(del.AnimationPlayer, AnimationPlayer.SignalName.AnimationFinished);
			del.QueueFree();
		}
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
