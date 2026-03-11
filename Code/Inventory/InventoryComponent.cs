using System;
using ZombieSurvival.PlayerLogic;

namespace Sandbox.Inventory;

public class InventoryComponent : Component
{
	public InventoryComponent LocalInventory { get; set; } = null;
	
	[Property] public PlayerComponent PlayerOwner { get; set; } = null;
	public NetList<ItemComponent> Items { get; set; } = new();
	[Property, Sync, Change(nameof(OnActiveItemIdxChanged))] public int ActiveItemIdx { get; private set; } = 0;
	[Property] public GameObject Container { get; set; } = null;
	[Property] private ItemDefinition _itemDefinition { get; set; } = null;
	
	
	protected override void OnStart()
	{
		if ( !IsProxy )
		{
			LocalInventory = this;
		}
	}
	
	protected override void OnDestroy()
	{
		if (!IsProxy)
		{
			LocalInventory = null;
		}
	}
	
	[Button]
	protected void GiveItem()
	{
		GrantItem(_itemDefinition);
	}

	// TODO: add built validatingations for item granting and equipping (check if item is in inventory when equipping, check if item can be added to inventory when granting)
	[Rpc.Host]
	public void EquipItem( ItemComponent item )
	{
		if ( item == null || Items == null ) return;

		var itemIdx = Items.IndexOf( item );
		if ( itemIdx < 0 || itemIdx >= Items.Count ) throw new IndexOutOfRangeException();

		ItemComponent lastItem = (ActiveItemIdx >= 0 && ActiveItemIdx < Items.Count) ? Items[ActiveItemIdx] : null;

		if ( lastItem == item && lastItem.WasActivated ) return;

		ActiveItemIdx = itemIdx;
		if (lastItem == item ) OnActiveItemIdxChanged( itemIdx, itemIdx );


		//if ( lastItem != null )
		//{
		//	lastItem.WasActivated = false;
		//	lastItem.OnHolster();
		//	lastItem.GameObject.Enabled = false;
		//lastItem?.GameObject.Network.Refresh();
		//}

		//item.GameObject.Enabled = true;
		//item.WasActivated = true;
		//item.OnEquip();
		//item.GameObject.Network.Refresh();
		//Network.Refresh();
	}

	private void OnActiveItemIdxChanged( int oldValue, int newValue )
	{
		Log.Info( "Active item index changed from " + oldValue + " to " + newValue );
		ItemComponent oldItem = (oldValue >= 0 && oldValue < Items.Count) ? Items[oldValue] : null;
		ItemComponent newItem = (newValue >= 0 && newValue < Items.Count) ? Items[newValue] : null;

		if ( Items == null ) return;
		if ( newValue < 0 || newValue >= Items.Count ) return;

		if (oldItem != null )
		{
			oldItem.WasActivated = false;
			oldItem.OnHolster();
			oldItem.GameObject.Enabled = false;
			//oldItem.GameObject.Network.Refresh();
		}
		if (newItem != null )
		{
			newItem.GameObject.Enabled = true;
			newItem.OnEquip();
			//newItem.GameObject.Network.Refresh();
		}
	}

	[Rpc.Host]
	public void GrantItem( ItemDefinition itemDefinition )
	{
		var item = itemDefinition?.Prefab.Clone( new Vector3() );
		if ( item != null )
		{
			item.NetworkSpawn();
			var itemComponent = item.GetComponent<ItemComponent>();
			AddItem( itemComponent );
		}
	}
	
	[Rpc.Host]
	public void AddItem( ItemComponent item )
	{
		if (Items.Contains(item) || item == null) return;

		item.Network.AssignOwnership( Network.Owner ?? null );
		item.OwnerPlayer = PlayerOwner;
		item.GameObject.SetParent( Container, false );
		Items.Add(item);
		item?.GameObject.Network.Refresh();
		item?.OnInventoryAdded();
		if ( ActiveItemIdx == Items.IndexOf( item ) )
		{
			item.GameObject.Enabled = true;
			EquipItem( item );
		} else
		{
			item.GameObject.Enabled = false;
			item.Refresh();
		}
	}
	
	[Rpc.Host]
	public void DetachItem(ItemComponent item)
	{
		if ( !Items.Contains( item ) || item == null ) return;

		item.OwnerPlayer = null;
		item.Network.DropOwnership();
		Items.Remove( item );
		item.GameObject.Parent = null;
		item.Refresh();
	}
	
	[Rpc.Host]
	public void RevokeItem( ItemComponent item )
	{
		if (!Items.Contains(item) || item == null) return;

		item.OwnerPlayer = null;
		item.Network.DropOwnership();
		Items.Remove(item);
		item.GameObject.Enabled = false;
		item.GameObject.Destroy();
	}
	
	
	[Rpc.Broadcast(NetFlags.HostOnly)]
	private void RpcUpdateParent(GameObject target, GameObject newParent)
	{
		if ( target == null ) return;
		
		target.Parent = newParent;
	}

	protected override void OnUpdate()
	{
		if ( IsProxy ) return;
		if ( Items == null || Items.Count == 0 ) return;

		if ( Input.Pressed( "attack1" ) && ActiveItemIdx >= 0 && ActiveItemIdx < Items.Count )
			Items[ActiveItemIdx]?.OnUse();

		for ( int i = 0; i < 6; i++ )
		{
			if ( Input.Pressed( "Slot" + (i + 1) ) && i < Items.Count && Items[i] != null )
				EquipItem( Items[i] );
		}
		// TODO: cycle items changing if the next/previous item is null (when next/previous item is ending of list)
		if ( Input.Pressed("slotprev") && ActiveItemIdx - 1 >= 0 && Items[ActiveItemIdx - 1] != null)
		{
			EquipItem( Items[ActiveItemIdx - 1] );
		}
		if (Input.Pressed("slotnext") && ActiveItemIdx + 1 < Items.Count && Items[ActiveItemIdx + 1] != null)
		{
			EquipItem( Items[ActiveItemIdx + 1] );
		}

	}
}
