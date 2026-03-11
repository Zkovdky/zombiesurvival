using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using Sandbox;
using Sandbox.Network;
using ZombieSurvival.PlayerLogic;

struct PlayerInfo
{
	public string Name;
	public SteamId SteamId;
}

namespace ZombieSurvival.NetworkLogic
{
	[Icon("network_wifi")]
	public sealed class NetworkManager : Component, Component.INetworkListener
	{
		static public NetworkManager LocalNetworkManager = null;
		// will start server if server is not active, can be disabled for client-only instances
		[Property] public bool StartServer { get; set; } = true;
		[Property] public GameObject PlayerPrefab { get; set; }
		[Property] public GameObject SpawnPoint { get; set; }
		[Property] public bool Whitelist { get; set; } = false;
		[Property] private HashSet<SteamId> Whitelisted { get; set; } = new HashSet<SteamId>();
		[Property] private List<PlayerInfo> EverConnectedPlayers = new List<PlayerInfo>();
		// Connection - PlayerComponent dictionary for easy access to player components based on their connection, will be updated on connect/disconnect
		public Dictionary<Connection, PlayerComponent> PlayersDictionary { get; protected set; } = new();
		public IReadOnlyCollection<PlayerComponent> Players => PlayersDictionary.Values;

		protected override async Task OnLoad()
		{
			if ( Scene.IsEditor )
				return;

			if ( StartServer && !Networking.IsActive )
			{
				LoadingScreen.Title = "Creating Lobby";
				await Task.DelayRealtimeSeconds( 0.1f );
				Networking.CreateLobby( new LobbyConfig() );
			}
		}

		public void OnActive( Connection channel )
		{
			var player = PlayerPrefab?.Clone(SpawnPoint.WorldPosition);
			var PC = player?.GetComponent<PlayerComponent>();
			player?.Name = $"Player-{channel.DisplayName}";
			player?.NetworkSpawn(channel);
			PC?.NetworkManager = this;
			PC?.PostNetworkSetHost();
			PC?.PostNetworkSetLocal();
			EverConnectedPlayers.Add( new PlayerInfo() { Name = channel.DisplayName, SteamId = channel.SteamId } );
			if ( !PlayersDictionary.TryAdd( channel, PC ) )
			{
				PlayersDictionary[channel] = PC;
			}
		}

		public bool AcceptConnection( Connection channel, ref string reason )
		{
			if (Whitelist)
			{
				if ( Whitelisted.Contains( channel.SteamId ) || channel.HasPermission("exceptwhitelist") )
				{
					return true;
				} else
				{
					reason = "Not whitelisted.";
					return false;
				}
			}
			PlayersDictionary.TryGetValue( channel, out var playerComponent );
			if ( playerComponent != null && playerComponent.IsDeveloper() )
			{
				foreach ( var player in Connection.All)
				{
					// if ( player.SteamId == 76561199806845752 ) continue;
					Player.Get(player)?.GrantAchievement("with_developer");
				}
			}
			return true;
		}

		public void OnDisconnected( Connection channel )
		{
			PlayersDictionary.Remove(channel);
		}

		[ConCmd("whoami")]
		public static void IsIHost(Connection caller)
		{
			Log.Info( $"{caller.DisplayName}. {caller.Name}. {caller.SteamId}@steam" );
			Log.Info( $"{caller.Id} ID" );
			Log.Info( $"IsHost: {caller.IsHost}. IP: {caller.Address}" );
			
		}
	}

	public interface INetworkManagerEvents
	{
		public void OnNetworkSet(Connection channel);
	}
	
}

