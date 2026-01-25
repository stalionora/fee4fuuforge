using UnityEngine;

public class StupidPlayerController : MonoBehaviour{
    [SerializeField]
    private Character Character;
    [SerializeField] 
    private InputHandler InputHandler;
    [SerializeField]
    private float Speed;

    private void Start(){
        _move = new CommandGroundMove(this.gameObject, Speed);
        _buffRotate = new CommandRotateVerticMouse(this.gameObject);
        _rotate = _buffRotate;
    }

    private void FixedUpdate(){
        _move.Execute(InputHandler.HandleKeyboardInput());
        _rotate.Execute(InputHandler.HandleMouseInput());
    }

	public void OnDisableRotation() {
		_rotate = _nullC;
	}

	public void OnEnableRotation() {
		_rotate = _buffRotate;
	}

	private Command _move;
    private Command _rotate;
    private Command _buffRotate;
    private Command _nullC = new CommandNull();
    private StanceState[] stances;
}

