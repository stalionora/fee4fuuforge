using UnityEngine;

public class StupidCharController : MonoBehaviour{
    [SerializeField]
    private Character Character;
    [SerializeField] 
    private InputHandler InputHandler;
    [SerializeField]
    private float Speed;

    private void Start(){
        _move = new CommandGroundMove(this.gameObject, Speed);
        _rotate = new CommandRotateVerticMouse(this.gameObject);
    }

    private void FixedUpdate(){
        _move.Execute(InputHandler.HandleKeyboardInput());
        _rotate.Execute(InputHandler.HandleMouseInput());
    }

    private void Attacking() {
        _buff = _rotate;
        _rotate = _nullC;
    }

    private void CameraControlling() {
        _rotate = _buff;
        _buff = _nullC;
    }


    private Command _move;
    private Command _rotate;
    private Command _buff;
    private Command _nullC = new CommandNull();
    private StanceState[] stances;
}

