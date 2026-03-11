using System;
using ZombieSurvival.NetworkLogic;
using Sandbox;
using Sandbox.Inventory;
using Sandbox.Modals;
using Sandbox.Services;


namespace ZombieSurvival.PlayerLogic
{
	public sealed class PlayerComponent : Component, PlayerController.IEvents
    {
    	static public PlayerComponent LocalPlayer { get; set; } = null;
    	
    	public NetworkManager NetworkManager { get; set; } = null;
    	
    	[Property] public PlayerController PlayerController { get; private set; } = null;
    	[Property] public CameraComponent PlayerCamera { get; private set; } = null;
    	[Property] public FirstPersonArms FirstPersonArms { get; set; } = null;
		[Property] public WorldModelController WorldModelController { get; set; } = null;
		[Property] public Dresser PlayerDresser { get; set; } = null;

	    [Property] public InventoryComponent PlayerInventory { get; set; } = null;
	    //[Property] public ChatTransiever PlayerChat { get; set; } = null;
	    
	    public Connection PlayerConnection => Network.Owner;
    	
    
    	[Rpc.Owner(NetFlags.HostOnly)]
    	public void PostNetworkSetLocal()
    	{
		    Log.Info("PostNetworkSetLocal");
    		if ( !IsProxy )
    		{
    			LocalPlayer = this;
    		}
		    // Sandbox.Services.Messaging
    	}
    
    	[Rpc.Host(NetFlags.HostOnly)]
    	public void PostNetworkSetHost()
    	{
			Log.Info("PostNetworkSetHost");
    	}
    	
    	protected override void OnStart()
    	{
    		if ( !IsProxy )
    		{
    			// LocalPlayer = this;
			    PlayerCamera?.IsMainCamera = true;
    			PlayerCamera?.Enabled = true;
			    Log.Info(Sandbox.Services.Players.Profile.Local.Avatar);
    		}
    		if ( IsProxy )
    		{
    			PlayerCamera?.Enabled = false;
    			PlayerCamera?.IsMainCamera = false;
    		}

		    PlayerDresser?.Apply();

		    //if ( IsDeveloper() )
		    //{
		    //  PlayerController.Renderer.Set("move_style", 1);
		    //}
	    }
    
    	protected override void OnUpdate()
    	{
    		if ( IsProxy ) return;

			if ( Input.Pressed( "menu" ) )
			{
				var TraceStart = PlayerCamera.WorldPosition;
				var TraceEnd = TraceStart + PlayerCamera.WorldRotation.Forward * 1000;
				var tr = Scene.Trace.Ray(TraceStart, TraceEnd).WithTag("player").IgnoreGameObject(this.GameObject).Run();
				if ( tr.Hit )
				{
					var targetPlayer = tr.GameObject.GetComponent<PlayerComponent>();
					if ( targetPlayer != null )
					{
						//targetPlayer.WorldModelController.HoldType = Sandbox.Citizen.CitizenAnimationHelper.HoldTypes.HoldItem;
						// log.info all player hierarchy
						foreach ( var go in tr.GameObject.GetAllObjects( true ) )
						{
							Log.Info( go );
						}
					}
				}
			}



			/*
    		if ( Input.Down( "view" ) && PlayerController != null)
    		{
    			PlayerController.Renderer.Set("b_firstperson", !PlayerController.ThirdPerson);
    			PlayerController.Renderer.RenderType = PlayerController.ThirdPerson
    				? ModelRenderer.ShadowRenderType.On
    				: ModelRenderer.ShadowRenderType.ShadowsOnly;
    		}
    		
    
    		// if ( Input.Down( "duck" ) && PlayerController != null && !PlayerController.ThirdPerson && !PlayerController.HideBodyInFirstPerson)
    		// {
    		// 	PlayerController.Renderer.Enabled = !PlayerController.IsDucking;
    		// }
    					*/
		}
    
    	protected override void OnFixedUpdate()
    	{
    		if (!Networking.IsHost) return;
		    
		    if ( this.GameObject.WorldPosition.z < -5000 )
		    {
			    ResetLocation();
		    }
		    
    		// if ( GameObject.WorldPosition.z < -5000 && Network.Owner != null)
    		// {
    		// 	Log.Info("Kick call worldz violation");
    		// 	GameObject.WorldPosition = new Vector3( 0, 0, 9999 );
			   //  Network.ClearInterpolation();
    		// 	Kick("[AC] WorldZ lenght violation", Network.Owner);
    		// }else if ( GameObject.WorldPosition.z < -5000 && Network.Owner == null )
		    // {
			   //  GameObject.WorldPosition = new Vector3( 0, 0, 9999 );
			   //  Network.ClearInterpolation();
		    // }
    	}
    
    	protected override void OnDestroy()
    	{
    		if ( !IsProxy )
    		{
    			LocalPlayer = null;
    		}
    	}
    
    	[Rpc.Host(NetFlags.HostOnly | NetFlags.Reliable | NetFlags.SendImmediate)]
    	static public void Kick( string reason, Connection conn )
    	{
    		if ( conn == null ) return;
    
    		PlayerComponent.Get( conn ).GrantAchievement("one_kicked");
    		
    		try
    		{
    			if ( string.IsNullOrEmpty( reason ) ) reason = "Kicked, Reason not provided.";
    			conn.Kick( reason );
    		}catch ( Exception ex )
    		{
    			Log.Error(ex);
    		}
    	}
	    
	    [Rpc.Host(NetFlags.HostOnly | NetFlags.Reliable | NetFlags.SendImmediate)]
	    static public void KickHost()
	    {
		    try
		    {
			    foreach (var conn in Connection.All.Where(x => !x.IsHost))
				{
					conn.Kick("Host kicked.");
				}
			    Game.Disconnect();
		    }
		    catch ( Exception ex )
		    {
			    Log.Error(ex);
		    }
	    }
		
	    [Rpc.Broadcast(NetFlags.HostOnly), Button]
	    public void ResetLocation()
	    {
		    this.GameObject.WorldPosition = new Vector3( 0, 0, 500 );
		    this.Network.ClearInterpolation();
	    }
	    
	    [Rpc.Owner(NetFlags.Reliable)]
	    public void GrantAchievement( string achievementId )
	    {
		    Sandbox.Services.Achievements.Unlock( achievementId );
	    }

	    public bool IsDeveloper()
	    {
		    return Network.Owner.SteamId == 76561199806845752;
	    }
		
	    
	    static public PlayerComponent Get( Connection conn )
    	{
    		return Game.ActiveScene.GetAllComponents<PlayerComponent>()
    			.FirstOrDefault( x => x.Network.Owner == conn );
    	}
    }
	
	// wrapper
	public class Player
	{
		static public PlayerComponent Get( Connection conn )
		{
			return Game.ActiveScene.GetAllComponents<PlayerComponent>()
				.FirstOrDefault( x => x.Network.Owner == conn );
		}

		static public PlayerComponent GetLocal()
		{
			return Game.ActiveScene.GetAllComponents<PlayerComponent>()
				.FirstOrDefault( x => !x.IsProxy );
		}

		static public PlayerComponent GetFromNetworkHelper(NetworkManager networkManager, Connection connection)
		{
			if ( networkManager?.PlayersDictionary.TryGetValue( connection, out var result ) == true )
			{
				return result;
			}

			return null;
		}
		
		public PlayerComponent PlayerComponent { get; private set; } = null;
	}
}
