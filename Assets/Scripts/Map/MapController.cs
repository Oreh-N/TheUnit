using MapSpace;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using Color = UnityEngine.Color;
using Map = MapSpace.Map;



public class MapController : MonoBehaviour, IMouseListener {
	public static MapController Instance;
	MapControllerData data = new MapControllerData();


	private void Awake()
	{
		if (Instance != null && Instance != this)
		{ Destroy(gameObject); }
		else
		{ Instance = this; }

		data.CurrBuilding = null;
	}

	private void Start()
	{ StartCoroutine(((IMouseListener)this).StartListening()); }


	private void Update()
	{
		if (!data.AllowBuilding || !data.CurrBuilding || !MainController.Instance.Ready) return;

		ShowIfFit(data.CurrBuilding);

		if (Input.GetKeyDown(KeyCode.Escape))
		{
			UIManager.Instance.ChangeCursor(true);
			int returnPrice = Player.Instance.data.Shop_.GetItemPrice(data.CurrBuilding.GetName());
			if (returnPrice > 0)
			{ /*Player.Instance.data.MainBuilding_.Earn(returnPrice);*/ }
			Destroy(data.CurrBuilding.gameObject);
		}
	}


	# region Grid

	public bool CanBePlaced(Building build)
	{
		if (!build || Map.IsOutOfMap(build.transform.position) || !MainController.Instance.Ready) return false;
		int teamID = build.GetTeamID();
		Vector3 center = MainController.Instance.GetTeam(teamID).GetTeamCenter();
		float radius = MainController.Instance.GetTeam(teamID).GetTeamBuildingRadius();
		var mapPos = Map.WorldToMap(build.transform.position);
		if (Vector3.Distance(build.transform.position, center) > radius ||
			Map.Layers.BuildingL.SquareAreaTypeIs(Layer<Building>.EmptyCell, mapPos, build.GetSize()))
		{ return false; }

		return true;
	}



	public void SpawnMovableBuild(GameObject build, int teamID)
	{
		if (data.CurrBuilding && !data.CurrBuilding.IsPlaced())
		{ UIManager.Instance.UpdatePanel(UIManager.PanelNames.WarningP, "Place or delete current building first"); return; }

		//if (!Player.Instance.Shop_.TryBuyItem(build.GetName(), Player.Instance.MainBuilding_))
		//{ return; }
		if (data.CurrBuilding != null) 
			RemoveCurrBuild();
		var b = SpawnBuilding(build, teamID, MouseController.GetMouseWorldPos());
		b.AddComponent<Movable>();
		Building building = b.GetComponent<Building>();
		if (building != null)
			data.CurrBuilding = building;
		data.AllowBuilding = true;
	}

	public void RemoveCurrBuild()
	{
		if (data.CurrBuilding != null)
		{
			Destroy(data.CurrBuilding.GameObject());
			data.CurrBuilding = null;
		}
	}

	private GameObject SpawnBuilding(GameObject buildPrefab, int teamID, Vector3 pos)
	{
		var obj = Creator.CreateBuilding(buildPrefab, pos);
		data.CurrBuilding = obj.GetComponent<Building>();
		((ITeamMember)data.CurrBuilding).SetTeam(teamID);

		return obj;
	}


	public void PlaceBuilding(Building b, Team t)
	{
		if (!t || !b) return;
		b.SetTeam(t.GetTeamID());
		b.Construct();
		data.CurrBuilding = null;
		data.AllowBuilding = false;
	}



	private void ShowIfFit(Building b)
	{
		if (!CanBePlaced(b))
		{
			b.GetSize();
			UIManager.Instance.ChangeCursor(false);
			BuildingManager.ColorCurrBuilding(b, Color.red);
		}
		else
		{
			UIManager.Instance.ChangeCursor(true);
			BuildingManager.ColorCurrBuilding(b, Color.green);
		}
	}

	public void MouseHitMapAction(int button)
	{
		if (data.CurrBuilding && 0 == button)
		{
			if (CanBePlaced(data.CurrBuilding))
			{ PlaceBuilding(data.CurrBuilding, MainController.Instance.GetTeam(data.CurrBuilding.GetTeamID())); }
			
		}
		
	}

	#endregion




	#region Debug
	[SerializeField] LayersNames Layer = 0;
	[SerializeField] bool Show = false;
	[SerializeField] bool WholeMapShow = false;

	private void OnDrawGizmosSelected()
	{
		if (!Show) return;

		Vector2Int size = Chunk.GetSize();
		if (WholeMapShow) size = Map.GetSize();

		if (Layer == LayersNames._BuildingL) PrintGizmos(Map.Layers.BuildingL, size, Color.deepSkyBlue);
		else if (Layer == LayersNames._InitL) PrintGizmos(Map.Layers.EnvL, size, Color.grey);
		else if (Layer == LayersNames._LootL) PrintGizmos(Map.Layers.LootL, size, Color.gold);
		else if (Layer == LayersNames._TreeL) PrintGizmos(Map.Layers.TreeL, size, Color.darkGreen);
		else if (Layer == LayersNames._UnitL) PrintGizmos(Map.Layers.UnitL, size, Color.violet);
		else PrintGizmos(Map.Layers.BuildingL, new Vector2Int(10, 10), Color.red);
	}

	private void PrintGizmos<T>(Layer<T> layer, Vector2Int size, Color color)
	{
		Gizmos.color = color;

		for (int i = 0; i < size.x; i++)
			for (int j = 0; j < size.y; j++)
			{ 
				if (layer != null && !layer.IsEmpty(new Vector2Int(i,j)))
					Gizmos.DrawCube(Map.MapToWorld(i, j), Map.GetCellSize());
			}
	}


	///**/
	//private void OnDrawGizmos()
	//{
	//	if (!Application.isPlaying || !MainController.Ready) return;

	//	var mapName = Map.MapNames.EnvMap;
	//	var size = Chunk.GetSize();
	//	//var size = Map.GetSize();

	//	for (int i = 0; i < size.x; i++)
	//		for (int j = 0; j < size.y; j++)
	//		{
	//			Vector2Int mpos = new Vector2Int(i, j);
	//			/**/
	//			var basicCell = Map.GetBasicCellInMap(mapName, mpos);
	//			if (basicCell == Map.CellType.WorkerUnit)
	//			{
	//				Gizmos.color = Color.blanchedAlmond;
	//				Gizmos.DrawCube(Map.MapToWorld(mpos), Map.GetCellSize());
	//			}
	//			if (basicCell == Map.CellType.MainBuild)
	//			{
	//				Gizmos.color = Color.darkRed;
	//				Gizmos.DrawCube(Map.MapToWorld(mpos), Map.GetCellSize());
	//			}
	//			if (basicCell == Map.CellType.Spawner)
	//			{
	//				Gizmos.color = Color.blueViolet;
	//				Gizmos.DrawCube(Map.MapToWorld(mpos), Map.GetCellSize());
	//			}
	//			if (basicCell == Map.CellType.Warehouse)
	//			{
	//				Gizmos.color = Color.deepPink;
	//				Gizmos.DrawCube(Map.MapToWorld(mpos), Map.GetCellSize());
	//			}
	//			if (basicCell == Map.CellType.BasicTower)
	//			{
	//				Gizmos.color = Color.greenYellow;
	//				Gizmos.DrawCube(Map.MapToWorld(mpos), Map.GetCellSize());
	//			}/*/

	//			if (Map.GetCellType(mapName, mpos) != Map.CellType.Empty)
	//			{
	//				int teamId = Map.GetCellTeamID(mapName, mpos);
	//				if (TeamCount() > teamId)
	//				{
	//					Team t = GetTeam(teamId);
	//					Gizmos.color = t.GetColor();
	//					Gizmos.DrawCube(Map.MapToWorld(mpos), Map.GetCellSize());
	//				}
	//			}
	//			/**/
	//		}
	//}
	///**/

	#endregion
}