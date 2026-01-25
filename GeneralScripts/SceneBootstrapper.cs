using UnityEngine;
public class SceneBootstrapper: MonoBehaviour {
	[SerializeField]
	CharStanceController CharStanceCntrl;
	[SerializeField]
	StanceTracker StanceTracker;
	[SerializeField]
	StupidPlayerController StupidCharCntrl;
	[SerializeField]
	StupidCameraController StupidCamCntrl;
	[SerializeField]
	InputHandler InputHandler;
	//[SerializeField]

	public void Awake() {
		
		//	stances
		FSMStance fsmStance = new FSMStance(CharStanceCntrl);
		CharStanceCntrl.OnWeaponChange.AddListener(fsmStance.SetStances);

		//	player 
		var playersStates = new PlayerActionState[] { 
			new PlayerActionStateNull(),
			new PlayerActionStateStancing(fsmStance,StanceTracker, StupidCamCntrl, StupidCharCntrl) 
		};
		FSMPlayer fsmPlayer = new FSMPlayer(playersStates);
		PlayerFSMTransitController playerStancing = new TransitionToStancing(playersStates[(int)CharActionStateNum.Stancing], fsmPlayer);
		PlayerFSMTransitController playerIdle = new TransitionToNull(fsmPlayer);

		//	events
		InputHandler.lkm.AddListener(playerStancing.ExecuteTransit);
		InputHandler.pkm.AddListener(playerIdle.ExecuteTransit);
	}
}
