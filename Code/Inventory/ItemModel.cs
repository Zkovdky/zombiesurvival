namespace Sandbox.Inventory;

public class ItemModel : Component, IItemModel
{
	[Property] private bool IsViewModel = false;
	[Property] private SkinnedModelRenderer _modelRenderer { get; set; } = null;
	
	public SkinnedModelRenderer GetModelRenderer()
	{
		return _modelRenderer;
	}
	
	[Button]
	private void LoadModel()
	{
		var itemData = GetComponentInParent<ItemComponent>()?.ItemData;
		_modelRenderer.Model = IsViewModel ? itemData?.ViewModel : itemData?.WorldModel;
	}
}
