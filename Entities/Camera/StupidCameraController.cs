using UnityEngine;

public class StupidCameraController: MonoBehaviour{
    [SerializeField]
    private InputHandler InputHandler;

    private void Start() {
        _baseCommand = new CommandRotateHorizMouse(this.gameObject);
        _nullCommand = new CommandNull();
        _followMouse = _baseCommand;
    }
    
    private void Update() { 
        _followMouse.Execute(InputHandler.HandleMouseInput());
    }

    public void OnDisableRotation() {
        _followMouse = _nullCommand;
	}

    public void OnEnableRotation() {
        _followMouse = _baseCommand;
    }


	private Command _followMouse;
    private Command _baseCommand;
    private Command _nullCommand;
}

