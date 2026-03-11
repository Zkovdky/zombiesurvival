using System;
using ZombieSurvival.PlayerLogic;

namespace Sandbox.Inventory;

// abstract
public class ItemComponent : Component
{
	[Property, Sync( SyncFlags.FromHost )] public Guid InstanceGuid { get; private set; } = Guid.Empty;
	
	[Sync] public PlayerComponent OwnerPlayer { get; set; } = null;
	
	[Property] public ItemDefinition ItemData { get; set; } = null;

	protected bool IsUsingNow => Input.Down( "attack1" );
	// protected bool IsActiveNow => InventoryComponen
	// protected InventoryComponent _inventoryComponent;
	public bool WasActivated = false;

	public ItemComponent() : base()
	{
		if (Networking.IsHost)
		{
			InstanceGuid = Guid.NewGuid();
		}
	}


	// public ItemComponent( InventoryComponent inventoryComponent ) : this()
	// {
	// 	_inventoryComponent = inventoryComponent;
	// }
	
	protected override void OnStart()
	{
		// OnHolster();
	}
	[Rpc.Host]
	public void Refresh()
	{
		this.GameObject.Network.Refresh();
	}

	[Rpc.Broadcast]
	public virtual void OnInventoryAdded() => Log.Info( $"OnInventoryAdded" );
	public virtual void OnInventoryFinished() => Log.Info( $"InventoryFinished called on {this.GameObject.Name}" );
	public virtual void OnEquip() => GameObject.Enabled = true;
	public virtual void OnHolster() => GameObject.Enabled = false;
	public virtual void OnUse() { }
}
