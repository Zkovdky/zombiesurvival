using System;
using Sandbox;
using ZombieSurvival.PlayerLogic;

[Icon("self_improvement")]
public sealed class FirstPersonArms : Component, PlayerController.IEvents
{
	[Property] private PlayerComponent _playerComponent = null;
	private PlayerController _playerController = null;

	[Property] public SkinnedModelRenderer ArmsModelRenderer = null;

	[Property]
	public SkinnedModelRenderer TargetModelRenderer =>
		ArmsModelRenderer.BoneMergeTarget ?? ArmsModelRenderer;

	protected override void OnStart()
	{
		if ( IsProxy )
		{
			ArmsModelRenderer.Enabled = false;
			GameObject.Enabled = false;
			this.Enabled = false;
			return;
		}

		if ( !IsProxy )
		{
			ArmsModelRenderer.RenderOptions.Game = false;
			ArmsModelRenderer.RenderOptions.Overlay = true;
		}
		_playerController = _playerComponent?.PlayerController;
	}

	protected override void OnUpdate()
	{
		if ( IsProxy || _playerComponent == null) return;

		ArmsModelRenderer.Enabled = !_playerComponent.PlayerController.ThirdPerson;
		ArmsModelRenderer.BoneMergeTarget?.Enabled = !_playerComponent.PlayerController.ThirdPerson;
		
		if ( ArmsModelRenderer.Enabled )
		{
			UpdateAnimations();
		}
	}

	protected void UpdateAnimations()
	{
		if ( IsProxy ) return;
		
		var localVelocity = _playerController.GameObject.WorldRotation.Inverse * _playerController.Velocity;
		var target = TargetModelRenderer;
		target.Set( "move_x", localVelocity.x );
		target.Set( "move_y", localVelocity.y );
		target.Set( "move_bob", _playerController.Velocity.Length );

		target.Set( "aim_pitch", _playerController.EyeAngles.pitch );
		
		target.Set( "b_grounded", _playerController.IsOnGround );
		target.Set( "b_sprint", Math.Abs(_playerController.Velocity.Length - _playerController.RunSpeed) < 10 );
		target.Set("b_lower_weapon", _playerController.IsDucking && TargetModelRenderer != ArmsModelRenderer);
		target.Set("b_grab", Input.Down("use"));
	}
	//
	// protected override void OnFixedUpdate()
	// {
	// 	
	// }

	public void OnJumped()
	{
		if ( IsProxy ) return;
		
		TargetModelRenderer.Set("b_jump", true);
	}
}
