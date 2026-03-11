using Sandbox;
using Sandbox.Citizen;
using static Sandbox.Citizen.CitizenAnimationHelper;

public sealed class WorldModelController : Component
{
	[Property] public SkinnedModelRenderer SkinnedModelRenderer { get; set; } = null;
	[Property, Sync, Change("OnHoldTypeChanged")] public HoldTypes HoldType { get; set; } = HoldTypes.None;

	protected override void OnStart()
	{
		if (IsProxy)
		{
			OnHoldTypeChanged(HoldType, HoldType);
		}
	}
	[Rpc.Host]
	public void AddInHolder(GameObject gameObject, string holderName)
	{
		if ( SkinnedModelRenderer == null ) return;
		var holder = SkinnedModelRenderer.GetAttachmentObject( holderName );
		if ( holder == null )
		{
			Log.Warning( $"Holder {holderName} not found on {SkinnedModelRenderer.GameObject.Name}" );
			return;
		}
		gameObject.SetParent( holder, false );
		//gameObject.Network.Refresh();
	}
	[Rpc.Host]
	public void RemoveFromHolder( GameObject gameObject )
	{
		gameObject.Parent = null;
		//gameObject.Network.Refresh();

	}


	[Rpc.Broadcast]
	public void SetParameter(string name, Vector3 value)
	{
		if ( SkinnedModelRenderer == null ) return;
		
		SkinnedModelRenderer.Set( name, value );
	}

	[Rpc.Broadcast]
	public void SetParameter( string name, Rotation value )
	{
		if ( SkinnedModelRenderer == null ) return;

		SkinnedModelRenderer.Set( name, value );
	}

	[Rpc.Broadcast]
	public void SetParameter( string name, int value )
	{
		if ( SkinnedModelRenderer == null ) return;

		SkinnedModelRenderer.Set( name, value );
	}

	[Rpc.Broadcast]
	public void SetParameter( string name, float value )
	{
		if ( SkinnedModelRenderer == null ) return;

		SkinnedModelRenderer.Set( name, value );
	}

	[Rpc.Broadcast]
	public void SetParameter( string name, bool value )
	{
		if ( SkinnedModelRenderer == null ) return;

		SkinnedModelRenderer.Set( name, value );
	}

	private void OnHoldTypeChanged(HoldTypes oldValue, HoldTypes newValue)
	{
		Log.Info( "HoldType changed to " + newValue);
		if ( SkinnedModelRenderer == null ) return;
		
		SkinnedModelRenderer.Set( "holdtype", (int)newValue );
	}
}
