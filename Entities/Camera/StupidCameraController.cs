using UnityEngine;

class StupidCameraController: MonoBehaviour{
    [SerializeField]
    private InputHandler InputHandler;

    private void Start() {
        _followMouse = new CommandRotateHorizMouse(this.gameObject);
    }

    private void FixedUpdate() { 
        _followMouse.Execute(InputHandler.HandleMouseInput());
    }

    private Command _followMouse;
}

