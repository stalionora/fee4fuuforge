public abstract class FSM {
	
}

public abstract class State {
	public virtual void MainEnter(FSMContext contxt) {
		Enter(contxt);
	}

	public abstract BasicStance Enter(FSMContext contxt);

	public abstract void Exit();


	private BasicStance _basicStance = BasicStance.Free;
}

//public abstract class Context{
//}