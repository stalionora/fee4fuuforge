using System.Collections.Generic;
using UnityEngine;

public class FSMStance{
	public FSMStance(CharStanceController charCntrl) {
		_context = new FSMStanceContext(charCntrl);
	}

	//public void SetStances(StanceState[] states, ItemController item){
	public void SetStances(StanceState[] states){
		//_context.SetItemController(item);
		for(int i = 0; i < states.Length; ++i) {
			_stances.Add(states[i].BasicStance,states[i]);
			Debug.Log("Added stance: " + states[i].BasicStance.ToString());
		}
	}

	public void StartTransition(BasicStance newStance){
		if(_stances.ContainsKey(newStance) == false) {
			Debug.Log("Empty stance");
			return;
		}
			
		if(_currentStance != null)
			_currentStance.Exit();
		_currentStance = _stances[newStance];
		_currentStance.MainEnter(_context);
	}

	private Dictionary<BasicStance, StanceState> _stances = new Dictionary<BasicStance, StanceState>();
	private StanceState _currentStance;
	private FSMStanceContext _context;
}

public class FSMStanceContext {
	public CharStanceController CharCntrl => _charCntrl;
	//public ItemController ItemController => _itemController;

	public FSMStanceContext(CharStanceController charCntrl) { 
		_charCntrl = charCntrl;
	}
	//public void  SetItemController(ItemController item) {
		//_itemController = item;
	//}

	//
	private CharStanceController _charCntrl;
	//private ItemController _itemController;

}
