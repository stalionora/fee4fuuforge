using UnityEngine;

public enum BasicStance { 
    center = 0, Right, UpRight, Up, UpLeft, Left, DownLeft, Down, DownRight, Free = 100
}

public abstract class StanceState{
    public BasicStance BasicStance => _basicStance;

	public StanceState(BasicStance stance) {
        _basicStance = stance;
    }

    public void MainEnter(FSMStanceContext contxt) {
        MoveInStancePosition(contxt);
        Enter(contxt);
	}

	public abstract BasicStance Enter(FSMStanceContext contxt);
    
    public abstract void Exit();

    private void MoveInStancePosition(FSMStanceContext contxt) { 
            contxt.CharCntrl.ItemController.SetMove(contxt.CharCntrl.Positions[_basicStance]);

	}

	private BasicStance _basicStance = BasicStance.Free;
}

//public class StanceCenter : StanceState{
//    public StanceCenter() : base(BasicStance.center) { }
//	public override BasicStance Enter(FSMStanceContext contxt){
//        Debug.Log("Entering Center BasicStance");
//        return BasicStance.center;
//    }

//    public override void Exit(){
//        Debug.Log("Exiting Center BasicStance");
//    }
//}
