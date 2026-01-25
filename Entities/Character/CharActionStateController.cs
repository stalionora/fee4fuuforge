
public abstract class PlayerFSMTransitController {
	public PlayerFSMTransitController(FSMPlayer fsm) {
		_fsm = fsm;
	}

	public abstract CharActionStateNum TransitStateNum();
	
	public void ExecuteTransit() {
		_fsm.ChangeState(TransitStateNum());
	}

	//public abstract void Transit();
	FSMPlayer _fsm;
}

public class TransitionToNull : PlayerFSMTransitController {
	public TransitionToNull(FSMPlayer fsm): base(fsm)  {
	}
	public override CharActionStateNum TransitStateNum() {
		return CharActionStateNum.Null;
	}
}

public class TransitionToStancing : PlayerFSMTransitController {
	public TransitionToStancing(PlayerActionState state, FSMPlayer fsm): base(fsm)  {
		_state = state;
	}

	public override CharActionStateNum TransitStateNum() {
		return CharActionStateNum.Stancing;
	}

	private PlayerActionState _state;
}
