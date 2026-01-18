using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using Unity.VisualScripting;

public class CharStanceController: MonoBehaviour{
	[SerializeField]
	private float MoveSpeed;
	[SerializeField]
	private ItemController _itemController;

	public ItemController ItemController => _itemController;
	public Dictionary<BasicStance, Vector3> Positions => _positions;

	public UnityEvent<StanceState[]> OnWeaponChange = new();

	public void FixedUpdate(){
		//_currentCommand.Execute(Vector3.zero);
	}

	//	predikate: positions.Length == stances.Length == amount of BasicStances
	public void InitializeWeapon(StanceState[] stances, Vector3[] positions){
		for(int i = 0; i < positions.Length; ++i) {
			Debug.Log($"Adding stance {stances[i].BasicStance} with position {positions[i]} at {i} iteration ");
			_positions.Add(stances[i].BasicStance, positions[i]);
		}
		_stances = stances;
		InitiailizeWeapon();
	}

	private void InitiailizeWeapon() {
		//this._itemController.Speed = Mathf.Abs((_positions[BasicStance.center].x - _positions[BasicStance.Right].x))/2;
		this._itemController.Speed = 10;
		Debug.Log($"Speed of weapon = {this._itemController.Speed}");
		OnWeaponChange.Invoke(_stances);
		_move = new CommandFreeMove(transform, MoveSpeed);
		_idle = new CommandNull();
		_currentCommand = _idle;
	}

	//
	private Command _move;
	private Command _idle;
	private Command _currentCommand;
	private StanceState[] _stances;
	private Dictionary<BasicStance, Vector3> _positions = new Dictionary<BasicStance, Vector3>();
}
