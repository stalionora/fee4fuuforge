using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public interface Command{
    //void Execute();
    void Execute(Vector3 direction);
}

public interface MoveWithCheck: Command {
    public void Init(Vector3 destination);
    public UnityEvent GetTrigger();
}

public class CommandNull: Command{
    public void Execute(Vector3 direction){
        // Do nothing
    }
}

public class CommandRotateHorizMouse: Command{
    public CommandRotateHorizMouse(GameObject gameobject){
        if (gameobject == null)
            Debug.LogError("GameObject is null in CommandRotateHorizMouse");
        _actor = gameobject;
        lastPosition = Input.mousePosition;
    }
    public void Execute(Vector3 mousePosition){
        _actor.transform.Rotate(Vector3.left, mousePosition.y - lastPosition.y, Space.Self);
        lastPosition = Input.mousePosition;
    }
    GameObject _actor;
    Vector2 lastPosition = Vector2.zero;
}

public class CommandRotateVerticMouse: Command{
    public CommandRotateVerticMouse(GameObject gameobject){
        if (gameobject == null)
            Debug.LogError("GameObject is null in CommandRotateHorizMouse");
        _actor = gameobject;
    }
    public void Execute(Vector3 mousePosition){
        _actor.transform.Rotate(Vector3.up, mousePosition.x - lastPosition.x, Space.Self);
        lastPosition = Input.mousePosition;
    }
    GameObject _actor;
    Vector2 lastPosition = Vector2.zero;
}

public class CommandGroundMove: Command{
    public CommandGroundMove(GameObject gameobject, float speed){
        if (gameobject == null)
            Debug.LogError("GameObject is null in CommandGroundMove");
        _actor = gameobject;
        _speed = speed;
        _rig = _actor.GetComponent<Rigidbody>();

	}

    public void Execute(Vector3 direction){
        _actor.transform.Translate(direction * Time.deltaTime * _speed);

    }

    GameObject _actor;
    Rigidbody _rig;
    Vector3 _normal = new Vector3(1, 1, 1);
    
    float _speed;
}

public class CommandFreeMove : Command {
    public CommandFreeMove(Transform actor, float speed) {
        _actor = actor;
        _speed = speed;
	}

    public virtual void Execute(Vector3 direction) {
        _actor.Translate(direction * Time.deltaTime * _speed);
    }

    Transform _actor;
    float _speed;
}

//  at the end of the move actor should be in the exact position, which which should have been sent as argument every frame?
public class CommandAddSpeed: MoveWithCheck {
    public UnityEvent OnReachingPoint = new();
    
    public CommandAddSpeed(Transform actor, float speed) {
        _actor = actor;
        _speed = speed; //  s
	}

    public void Execute(Vector3 destination) {
        buf__ = _direction * _speed * Time.deltaTime;
		_actor.Translate(buf__);
        Debug.Log($"translate for = {buf__}");
		if(Vector3.Normalize(destination - _actor.position) != _direction)
            OnReachingPoint.Invoke();
	}

    public UnityEvent GetTrigger() {
        return OnReachingPoint;
    }

    public void Init(Vector3 destination) {
        _direction = Vector3.Normalize(destination - _actor.position);

	}

	//
	private Transform _actor;
    private Vector3 _direction;
    private Vector3 buf__;
    
    //
    private float _speed;
}