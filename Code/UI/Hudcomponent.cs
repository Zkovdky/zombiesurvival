using Sandbox;
using ZombieSurvival.PlayerLogic;

public sealed class HUD : Component
{
	static public HUD LocalHUD { get; protected set; } = null; 
		
	[Property] private ScreenPanel _screenPanel { get; set; }

	protected override void OnStart()
	{
		if ( IsProxy ) return;
		
		LocalHUD = this;
		_screenPanel?.TargetCamera = PlayerComponent.LocalPlayer?.PlayerCamera;
	}

	protected override void OnDestroy()
	{
		if ( IsProxy ) return;
		
		LocalHUD = null;
	}
}
