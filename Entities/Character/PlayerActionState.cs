using UnityEngine;

public abstract class PlayerActionState {
	public abstract PlayerActionState Enter();
	public void ExecuteExit(PlayerActionState baseState) {
		Exit();
		baseState.Enter();
	}
	protected abstract void Exit();
}

public class PlayerActionStateNull : PlayerActionState {
	public override PlayerActionState Enter() {
		Debug.Log($"Entering {this.ToString()} state");
		return this;
	}
	protected override void Exit() {
		// Do nothing
	}

	private StupidCameraController _camera;
	private StupidPlayerController _player;
}

public class PlayerActionStateStancing : PlayerActionState {
	public PlayerActionStateStancing(FSMStance fsmStance, StanceTracker stanceTracker, StupidCameraController camera, StupidPlayerController player) {
		_fsmStance = fsmStance;
		_stanceTracker = stanceTracker;
		_camera = camera;
		_player = player;
	}


	public override PlayerActionState Enter() {
		Debug.Log($"Entering {this.ToString()} state");
		_camera.OnDisableRotation();
		_player.OnDisableRotation();
		_stanceTracker.OnStanceChange.AddListener(_fsmStance.StartTransition);
		// + enabling tracker
		return this;
	}

    protected override void Exit() {
		_camera.OnEnableRotation();
		_player.OnEnableRotation();
		_stanceTracker.OnStanceChange.RemoveListener(_fsmStance.StartTransition);
		// + disabling tracker
	}

	private StanceTracker _stanceTracker;
	private FSMStance _fsmStance;
	private StupidCameraController _camera;
	private StupidPlayerController _player;
}