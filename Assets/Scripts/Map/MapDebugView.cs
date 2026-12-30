using System;
using MapSpace;
using UnityEngine;


// AI generated
public class MapDebugView : MonoBehaviour
{
	[SerializeField] LayersNames layerName = LayersNames._InitL;
	[SerializeField] bool show = true;
	[SerializeField] bool countWrites = true;	// Look if cells was rewritten several times
												// (turn it off if you want to see current layer state)

	Renderer rend;
	Texture2D texture;
	Action unsubscribe;
	int[,] writes;
	bool dirty;


	void Awake()
	{
		rend = GetComponent<Renderer>();
		rend.enabled = false; // nothing to show yet

		if (Map.Layers != null) Setup();
		else MapLayers.LayersCreated += Setup;
	}

	void Setup()
	{
		Vector2Int size = Map.GetSize();
		texture = new Texture2D(size.x, size.y, TextureFormat.RGBA32, false);
		texture.filterMode = FilterMode.Point;
		texture.wrapMode = TextureWrapMode.Clamp;
		rend.material.mainTexture = texture;

		Place(size);
		ShowSelected();
	}

	void Place(Vector2Int size)
	{
		Vector3 first = Map.MapToWorld(0, 0);
		Vector3 last = Map.MapToWorld(size.x - 1, size.y - 1);
		Vector3 cell = Map.GetCellSize();

		transform.position = (first + last) / 2f + Vector3.up * 0.1f;
		transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		transform.localScale = new Vector3(size.x * cell.x, size.y * cell.z, 1f);
	}

	void ShowSelected()
	{
		switch (layerName)
		{
			case LayersNames._BuildingL: View(Map.Layers.BuildingL, Color.cyan); break;
			case LayersNames._InitL: View(Map.Layers.InitL, Color.grey); break;
			case LayersNames._LootL: View(Map.Layers.LootL, Color.yellow); break;
			case LayersNames._TreeL: View(Map.Layers.TreeL, Color.green); break;
			case LayersNames._UnitL: View(Map.Layers.UnitL, Color.magenta); break;
		}
	}

	void View<T>(Layer<T> layer, Color color)
	{
		unsubscribe?.Invoke(); // stop listening to the old layer
		unsubscribe = null;
		if (layer == null) return;

		writes = new int[texture.width, texture.height];

		for (int x = 0; x < texture.width; x++)
			for (int y = 0; y < texture.height; y++)
			{
				bool filled = !layer.IsEmpty(new Vector2Int(x, y));
				writes[x, y] = filled ? 1 : 0;

				Color initial = countWrites ? Color.green : color;
				texture.SetPixel(x, y, filled ? initial : Color.clear);
			}
		dirty = true;

		void OnCellChanged(Vector2Int cell)
		{
			int count = ++writes[cell.x, cell.y];
			Color c;

			if (countWrites)
				c = count == 1 ? Color.green : count == 2 ? Color.yellow : Color.red;
			else
				c = layer.IsEmpty(cell) ? Color.clear : color;

			texture.SetPixel(cell.x, cell.y, c);
			dirty = true;
		}

		layer.CellChanged += OnCellChanged;
		unsubscribe = () => layer.CellChanged -= OnCellChanged;
	}

	void LateUpdate()
	{
		rend.enabled = show && texture != null;
		if (!dirty) return;
		texture.Apply();
		dirty = false;
	}

	void OnValidate()
	{ if (Application.isPlaying && texture != null) ShowSelected(); }

	void OnDestroy()
	{
		MapLayers.LayersCreated -= Setup;
		unsubscribe?.Invoke();
		if (texture != null) Destroy(texture);
	}
}