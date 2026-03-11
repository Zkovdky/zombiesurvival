using Sandbox.Citizen;

namespace Sandbox.Inventory;

[AssetType(Category="Inventory", Extension="swep", Name = "SWEP Definition", Flags = AssetTypeFlags.IncludeThumbnails)]
[Icon("brick")]
public class ItemDefinition : GameResource
{
	[Property] public GameObject Prefab { get; set; } = null;
	[Property, ImageAssetPath] public string Icon { get; set; }
	[Property] public string Name { get; set; }
	[Property] public string Description { get; set; }
	[Property] public int Price { get; set; }
	[Property] public Model ViewModel { get; set; } = null;
	[Property] public Model WorldModel { get; set; } = null;
	[Property] public Vector3 WorldModelOffset { get; set; }
	[Property] public Vector3 WorldModelRotationOffset { get; set; }
	[Property] public CitizenAnimationHelper.HoldTypes WorldModelHoldType { get; set; } = CitizenAnimationHelper.HoldTypes.Pistol;
	// [Property] public bool ViewModelAlreadyContainsArms { get; set; } = false;
}
