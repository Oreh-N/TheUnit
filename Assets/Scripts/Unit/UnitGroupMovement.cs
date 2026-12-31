using MapSpace;
using System;
using System.Collections.Generic;
using UnityEngine;

public static class UnitGroupMovement
{
	static List<UnitMovement> _units = new List<UnitMovement>();
	static int _movingUnitsCount = 0;

	public static void MoveMe(UnitMovement unit)
	{
		if (_movingUnitsCount == 0)
			_movingUnitsCount = UnitSelectionManager.Instance.UnitsSelected.Count;

		_units.Add(unit);

		if (_units.Count == _movingUnitsCount)
		{
			FindTargets();
			_units.Clear();
			_movingUnitsCount = 0;
		}
	}

	private static void FindTargets()
	{
		Vector3 pos = MouseController.GetMouseWorldPos();
		if (pos == Vector3.zero || Map.IsOutOfMap(pos)) return;

		float distBetween = 5f;
		Vector3 forward = new Vector3(-1f, 0f, -0.5f).normalized;
		Vector3 right = Vector3.Cross(Vector3.up, forward);

		// the two sides of the rhombus, 45° to each side of forward
		Vector3 sideA = (forward + right).normalized;
		Vector3 sideB = (forward - right).normalized;

		int columns = Mathf.CeilToInt(Mathf.Sqrt(_units.Count));

		for (int i = 0; i < _units.Count; i++)
		{
			int x = i % columns; // place in the row
			int z = i / columns; // row number

			Vector3 target = pos + (sideA * x + sideB * z) * distBetween;
			if (Map.IsOutOfMap(target)) target = pos;

			_units[i].SetTargetPositionInGroup(target);
		}
	}

}

// Map:
//	|---|---| Right	(X)
//	| 2 | 1 |
//	|___|___|
//	| 3 | 4 |
//	|___|___|
// Left		Camera and (0,0,0)
// (Z)
//
//
//