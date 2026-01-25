using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class InputHandler: MonoBehaviour{
    public UnityEvent lkm = new();
    public UnityEvent pkm = new();

    private void Start() {
        Cursor.visible = false;
        _actions = new InputSystemActions();
        InputSystem.actions.Disable();
        _actions.Enable();
        //_input
        //_actions = _input.currentActionMap.actions.
        _actions.UI.Point.ReadValue<Vector2>(); HandleMouseInput();
        _actions.UI.Click.started += ctx =>{ Debug.Log("lkm"); lkm.Invoke(); };
        _actions.UI.RightClick.started += ctx => { Debug.Log("pkm"); ; pkm.Invoke(); };
	}

    void Update(){
        _dir.x = Input.GetAxis("Horizontal");
        _dir.z = Input.GetAxis("Vertical");
    }

    public Vector3 HandleKeyboardInput(){
        return _dir;
    }

    public Vector2 HandleMouseInput(){
        return _actions.UI.Point.ReadValue<Vector2>();
        //return InputSystem.UI.Position;
    }

    Vector3 _dir = Vector3.zero;
    private InputSystemActions _actions;
}

