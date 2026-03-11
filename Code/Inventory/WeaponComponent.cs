using Sandbox.Citizen;
using System.Numerics;
using ZombieSurvival.PlayerLogic;

namespace Sandbox.Inventory;

public class WeaponComponent : ItemComponent
{
	public FirstPersonArms FirstPersonArms { get; set; } = null;
	
	[Property] public SkinnedModelRenderer ViewModelComponent { get; set; } = null;
	[Property] public SkinnedModelRenderer WorldModelComponent { get; set; } = null;
	
	private SkinnedModelRenderer Renderer => FirstPersonArms.TargetModelRenderer;

	protected override void OnAwake()
	{
		base.OnAwake();
	}

	public override void OnInventoryAdded()
	{
		Log.Info( $"WeaponComponent added to inventory of {OwnerPlayer.GameObject.Name}. IsProxy: {IsProxy}" );
		if ( !IsProxy )
		{
			FirstPersonArms = OwnerPlayer.FirstPersonArms;
			ViewModelComponent?.Set( "b_holster", true );
		}
	}
	
	protected override void OnStart()
	{
		// OnHolster();
		ViewModelComponent.Model = ItemData?.ViewModel;
		WorldModelComponent.Model = ItemData?.WorldModel;
		WorldModelComponent.GameObject.Network.Refresh();
	}

	protected override void OnDestroy()
	{
		ViewModelComponent?.Destroy(); 
		WorldModelComponent?.Destroy(); 
	}
	
	[Button]

	public override void OnEquip()
	{
		if ( !IsProxy )
		{
			var renderOptions = ViewModelComponent?.RenderOptions;
			if ( renderOptions != null )
			{
				renderOptions.Game = false;
				renderOptions.Overlay = true;
			}

			ViewModelComponent.GameObject.Parent = OwnerPlayer.FirstPersonArms.ArmsModelRenderer.GameObject;
			OwnerPlayer.FirstPersonArms.ArmsModelRenderer.BoneMergeTarget = ViewModelComponent;
			ViewModelComponent?.Set( "b_holster", false );
		}

		OwnerPlayer.WorldModelController.AddInHolder( WorldModelComponent.GameObject, "hold_R" );
		OwnerPlayer.WorldModelController.HoldType = ItemData?.WorldModelHoldType ?? CitizenAnimationHelper.HoldTypes.Pistol;

		WorldModelComponent.GameObject.LocalPosition = ItemData?.WorldModelOffset ?? Vector3.Zero;
	}
	[Button]
	public override void OnHolster()
	{
		var renderOptions = ViewModelComponent?.RenderOptions;
		renderOptions.Game = true;
		renderOptions.Overlay = false;
		FirstPersonArms?.ArmsModelRenderer.BoneMergeTarget = null;
		ViewModelComponent?.Set( "b_holster", true );
		ViewModelComponent?.GameObject.Parent = GameObject;
		WorldModelComponent?.GameObject.Parent = GameObject;
		OwnerPlayer.WorldModelController.HoldType = CitizenAnimationHelper.HoldTypes.None;
		WorldModelComponent?.GameObject.Network.Refresh();
	}


	public override void OnUse()
	{
		if ( !IsProxy )
		{
			ViewModelComponent?.Set("b_attack", true);
			OwnerPlayer.WorldModelController.SetParameter("b_attack", true);
		}
	}
}
