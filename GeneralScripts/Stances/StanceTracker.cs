using UnityEngine;
using UnityEngine.Events;

public class StanceTracker: MonoBehaviour{
    [SerializeField]
    StanceRepresentation Representation;
    [SerializeField]
    private InputHandler InputHandler;
    [SerializeField]
    private int AmountOfStances;

    public UnityEvent<BasicStance> OnStanceChange = new();
    
    private void Start() { 
        var sfpc = new SunFlowerProjectionController(new SunFlowerProjectionStrategy(3f / 4f), AmountOfStances);
        _pointsProjector = sfpc;
        _pointsProjector.ProjectPoints();
        _lastStanceNumber = BasicStance.Free;
        
        Representation.Initialize(new SunFlowerAreaProjector(sfpc));
    }
    
    //public StanceTracker(ScreenProjectionController projector = null, ProjectionStrategy strategy = null) { 
    //    if (strategy == null){
    //        _projectionStrategy = new SunFlowerProjectionStrategy(2f/4f);
    //        _pointsProjector = new SunFlowerProjectionController(_projectionStrategy as SunFlowerProjectionStrategy, 100);
    //    }
    //    else { 
    //    _pointsProjector = projector;
    //    _projectionStrategy = strategy;
    //    }
    //}
    
    private void Update() {
        CalculateStance();   
    }

    public BasicStance CalculateStance() {
        //  check possibility of stance transition
        var mousePosition = InputHandler.HandleMouseInput();
        _currentStanceNumber = (BasicStance)(_pointsProjector.FindAreaOfPoint(mousePosition));
        //Debug.Log(mousePosition);
        if(_currentStanceNumber != _lastStanceNumber) {
            OnStanceChange.Invoke(_currentStanceNumber);
            _lastStanceNumber = _currentStanceNumber;
		}
		if((int)_currentStanceNumber >= _pointsProjector.AmountOfPoint)
            return BasicStance.Free;
        return _currentStanceNumber;
    }


    ScreenProjectionController _pointsProjector;

    BasicStance _lastStanceNumber = 0;
    BasicStance _currentStanceNumber = 0;

}
