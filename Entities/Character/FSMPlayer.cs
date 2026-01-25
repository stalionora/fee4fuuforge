using UnityEngine;
using System.Collections.Generic;

public class FSMPlayer {

	//	once initialized, the FSMPlayer will not change its states
	public FSMPlayer(PlayerActionState[] states) {
		for(int i = 0; i < states.Length; ++i)
			_states.Add((CharActionStateNum) i,states[i]);
	}

	public void ChangeState(CharActionStateNum nextState) {
		if(nextState == _currentStateNum)
			return;
		_states[_currentStateNum].ExecuteExit(_states[0]);
		_states[nextState].Enter();
		_currentStateNum = nextState;
	}

	//public void ChangeState() {
	//	if(_currentTransition.TransitStateNum() == _currentStateNum)
	//		return;
	//	_states[_currentStateNum].Exit();
	//	_currentTransition.Transit();
	//}

	private CharActionStateNum _currentStateNum;
	private Dictionary<CharActionStateNum,PlayerActionState> _states = new();
	//private ActionTransition _currentTransition;
}

public enum CharActionStateNum {
	Null,
	Stancing
}