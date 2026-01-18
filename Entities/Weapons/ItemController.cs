using UnityEngine;
//using UnityEngine.Events;
public class ItemController: MonoBehaviour {
	public float Speed { get; set; }

	void Start() {
		//_rigBody = this.transform.gameObject.AddComponent<Rigidbody>();
		_moveCom = new CommandAddSpeed(transform, Speed);
		_nullCom = new CommandNull();
		_currentCom = _nullCom;
	}

	public void SetMove(Vector3 direction) {
		_destination = direction;
		_currentCom = _moveCom;
		_moveCom.Init(direction);
		_moveCom.GetTrigger().AddListener(StopMove);
		Debug.Log($"Start moving sword to: {direction}");

	}

	public void StopMove() {
		_moveCom.GetTrigger().RemoveListener(StopMove);
		//_destination = new Vector3(float.NaN, float.NaN, float.NaN);
		_currentCom = _nullCom;
		Debug.Log("Stop moving s");
	}

	void FixedUpdate() {
		//if (_destination == this.transform.position) {
		//	_currentCommand = _nullCommand;
		//	return;
		//}
		if (_destination != transform.position)
			_currentCom.Execute(_destination);
				
	}

	private MoveWithCheck _moveCom;
	private Command _nullCom;
	private Command _currentCom;
	private Vector3 _destination;
	//private Rigidbody _rigBody;
}
