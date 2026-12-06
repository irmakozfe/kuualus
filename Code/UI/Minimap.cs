using Godot;
using System;
namespace Thrust.UI{
public partial class Minimap : SubViewportContainer
{
	[Export] private SubViewport _subViewport;
	[Export] private Camera2D _camera;
	[Export] private TileMapLayer _tileMap;

	[Export] private Vector2 _offset = new Vector2(0, -300);  
	[Export] private float _padding = 0.9f;                   

	private const int MinimapOnlyLayer= 1;
		public override void _Ready()
		{
			GD.Print("Minimap ready");
			_subViewport.World2D = GetViewport().World2D;

			GetTree().Root.SetCanvasCullMaskBit(MinimapOnlyLayer, false);
			_subViewport.CanvasCullMask = 1u << MinimapOnlyLayer;   			

			FitLevel();
		}


		private void FitLevel()
		{
			Rect2I usedCells = _tileMap.GetUsedRect();
			Vector2 tileSize = _tileMap.TileSet.TileSize;

			Vector2 levelStart = _tileMap.ToGlobal(usedCells.Position * tileSize);
			Vector2 levelSize = usedCells.Size * tileSize * _tileMap.GlobalScale;

			_camera.GlobalPosition = levelStart + levelSize / 2 + _offset;

			Vector2 mapSize = Size;
			float zoom = Mathf.Min(mapSize.X / levelSize.X, mapSize.Y / levelSize.Y) * _padding;			
			_camera.Zoom = new Vector2(zoom, zoom);

		}



}
}
