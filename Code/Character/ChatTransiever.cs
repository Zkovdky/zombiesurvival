using Sandbox.Utility;

namespace ZombieSurvival.PlayerLogic;

public struct ChatMessage
{
	public ChatMessage( Connection sender, string text )
	{
		SenderDisplayName = sender.DisplayName;
		SenderSteamId = sender.SteamId;
		Text = text;
	}
	public string SenderDisplayName { get; private set; }
	public SteamId SenderSteamId { get; private set; }
	public string Text { get; private set; }
}


public class ChatTransiever : Component
{
	public static ChatTransiever LocalChat { get; set; } = null;
	public List<ChatMessage> Messages = new();
	
	// public void SendMessage(string message)
	// {
	// 	if ( IsProxy ) return;
	// 	if ( string.IsNullOrEmpty( message ) ) return;
	// 	
	// 	var buildMessage = new ChatMessage(Rpc.Caller,  message);
	// 	
	// 	RecieveMessage(buildMessage);
	// }

	protected override void OnStart()
	{
		//if (IsProxy) return;
		
		Messages.Clear();
		LocalChat = this;
	}

	protected override void OnDestroy()
	{
		//if ( IsProxy ) return;
		
		Messages.Clear();
		LocalChat = null; 
	}


	[Rpc.Broadcast(NetFlags.Reliable)]
	public void BroadcastMessage(string Text)
	{
		// if ( IsProxy ) return;
		
		ChatMessage msg = new ChatMessage(Rpc.Caller, Text);
		AddMessage_Impl( msg );
	}

	[ConCmd( "sendmsg" )] 
	public static void SendMessage( string message )
	{
		if ( message == "bloxwich" )
		{
			Player.Get(Rpc.Caller)?.GrantAchievement("secret_phrase");
		}
		ChatTransiever.LocalChat.BroadcastMessage(message);
	}

	[ConCmd( "getmsg" )]
	public static void GetMessages()
	{
		foreach ( var msg in LocalChat.Messages )
		{
			Log.Info($"[CHAT] {msg.SenderDisplayName}: {msg.Text}");
		}
	}
	
	private void AddMessage_Impl( ChatMessage message )
	{
		// if ( IsProxy ) return;
		
		if ( Messages.Count >= 99 ) Messages.RemoveAt( 0 );
		Messages.Add(message);
		Log.Info($"[CHAT] {message.SenderDisplayName}: {message.Text}");
	}
}
