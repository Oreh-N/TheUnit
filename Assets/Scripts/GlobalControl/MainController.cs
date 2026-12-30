using MapSpace;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MainController : MonoBehaviour, ILoadable
{
	public bool Ready { get; private set; } = false;


	public event Action<float> ProgressChanged;
	public float InitializationProgress { get; private set; } = 0; // Range: <0, 1>
	public int ManagersCount { get; private set; } = 7;

	public static MainController Instance;
	public static Plane groundPlane;
	GameObject managers;
	Team[] _teams;



	private void Awake()
	{
		if (Instance != null && Instance != this)
		{ Destroy(gameObject); }
		else
		{ Instance = this; }

		groundPlane = new Plane(Vector3.up, new Vector3(0, 0, 0));
		managers = GameObject.Find("___Managers___");  // This object needed to control flow of scripts initialization
		if (!managers) Debug.Log("Can't find manager holder");
	}

	private void Start()
	{
		StartCoroutine(Initialize());

	}

	public IEnumerator Initialize()
	{
		int stepIdx = 0;

		managers.AddComponent<MapController>();
		yield return new WaitUntil(() => Map.Ready());
		((ILoadable)this).RegisterProgress(++stepIdx);
		
		managers.AddComponent<MouseController>();

		managers.AddComponent<UIManager>();
		yield return new WaitUntil(() => UIManager.Instance.Ready());
		((ILoadable)this).RegisterProgress(stepIdx = stepIdx+2);

		managers.AddComponent<Player>();
		yield return new WaitUntil(() => Player.Instance.Ready());
		((ILoadable)this).RegisterProgress(++stepIdx);

		managers.AddComponent<BuildingManager>();
		yield return new WaitUntil(() => BuildingManager.Instance.Ready());
		((ILoadable)this).RegisterProgress(++stepIdx);

		managers.AddComponent<UnitSelectionManager>();
		UnitSelectionManager.Instance.GroundMarker = GameObject.FindWithTag("Marker");
		if (!UnitSelectionManager.Instance.GroundMarker)
			Debug.Log("Didn't find ground marker for UnitSelectionManager");
		UnitSelectionManager.Instance.GroundMarker.SetActive(false);
		yield return new WaitUntil(() => UnitSelectionManager.Instance.Ready);
		((ILoadable)this).RegisterProgress(++stepIdx);

		// NAMES MUST BE DIFFERENT!!! (otherwise rewrites existed controller)
		_teams = new Team[3] {
			Player.Instance.Setup(new Vector2Int(50, 50), Color.violetRed, "Nuts"),
			CreateEnemy(new Vector2Int(700,800), Color.darkGreen, ":3"),
			CreateEnemy(new Vector2Int(50, 150), Color.darkBlue, "Alice")
		};


		managers.AddComponent<MapSpace.EnvManager>();   // TEAMS HAVE TO BE CREATED FIRST!
		yield return new WaitUntil(() => EnvManager.Instance.Ready);
		((ILoadable)this).RegisterProgress(++stepIdx);

		foreach (var t in _teams) t.CreateBase();
		Ready = true;
	}

	/// <summary>
	/// 
	/// </summary>
	/// <param name="stepIdx">Starting from 1</param>
	void ILoadable.RegisterProgress(int stepIdx) 
	{
		if (ProgressChanged == null) 
		{ Debug.Log($"No subscribers in ProgressChanged. Step: {stepIdx}"); return; }
		InitializationProgress = Mathf.Lerp(0, 1, (float)stepIdx / (float)ManagersCount);
		ProgressChanged?.Invoke(InitializationProgress);
	}

	public IReadOnlyCollection<IReadOnlyTeam> GetAllTeams() => _teams;

	/// <summary>
	/// Returns team by its ID
	/// </summary>
	/// <param name="teamID"></param>
	/// <returns>Returns team if exists, else returns null</returns>
	public Team GetTeam(int teamID)
	{
		if (_teams == null || teamID < 0 || teamID >= _teams.Length)
			return null;
		if (teamID < _teams.Length)
			return _teams[teamID];
		return null;
	}

	private Team CreateEnemy(Vector2Int pos, Color c, string name)
	{
		var enemy = new GameObject($"{name}_EnemyController").AddComponent<EnemyController>();
		enemy.Setup(pos, c, name);

		return enemy;
	}

	public int TeamCount() { return _teams.Length; }

}

