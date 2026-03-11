using Sandbox;

[Icon("accessibility_new")]
[EditorHandle("materials/gizmo/spawnpoint.png")]
public sealed class AdvancedSpawnPoint : Component
{
	[DefaultValue("#E3510D")]
	[Property] public Color Color = "#E3510D";

	protected override void DrawGizmos()
	{
		base.DrawGizmos();
		Model model = Model.Load("models/editor/spawnpoint.vmdl");
		Gizmo.Hitbox.Model(model);
		Gizmo.Draw.Color = this.Color.WithAlpha(Gizmo.IsHovered || Gizmo.IsSelected ? 0.7f : 0.5f);
		SceneModel sceneModel = Gizmo.Draw.Model(model);
		if (sceneModel == null)
			return;
		sceneModel.Flags.CastShadows = true;
	}
}
