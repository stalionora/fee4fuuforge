using UnityEngine;
public class SceneBootstrapper: MonoBehaviour {
	[SerializeField]
	CharStanceController CharStanceCntrl;
	[SerializeField]
	StanceTracker StanceTracker;
	[SerializeField]
	StupidCharController StupidCharCntrl;
	[SerializeField]
	public void Awake() {
		FSMStance fsmStance = new FSMStance(CharStanceCntrl);
        
		CharStanceCntrl.OnWeaponChange.AddListener(fsmStance.SetStances);
		StanceTracker.OnStanceChange.AddListener(fsmStance.StartTransition);

	}
}
