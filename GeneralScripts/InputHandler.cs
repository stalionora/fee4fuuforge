using Unity.VisualScripting;
using UnityEngine;

public class InputHandler: MonoBehaviour{
    private void Start(){
        Cursor.visible = false;
    }
    void Update(){
        _dir.x = Input.GetAxis("Horizontal");
        _dir.z = Input.GetAxis("Vertical");
    }

    public Vector3 HandleKeyboardInput(){
        return _dir;
    }

    public Vector2 HandleMouseInput(){
        return Input.mousePosition; 
    }

    Vector3 _dir = Vector3.zero;
}

