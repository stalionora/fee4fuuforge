using UnityEngine;
//using UnityEngine.Windowing;

//  model
public abstract class ScreenProjectionController {
    public int AmountOfPoint => _amountOfPoint;
    public float WindowWidth => _windowWidth;
    public float WindowHeight => _windowHeight;
    public ProjectionStrategy ProjectionStrategy => _projectionStrategy;
    public Vector3[] Points => _points;

    public ScreenProjectionController(ProjectionStrategy projectionStrategy, int amount){
        if(amount == 0)
            throw new System.ArgumentException("Zero value of point's amount");
        _amountOfPoint = amount;
        _projectionStrategy = projectionStrategy;
        _points = new Vector3[amount];
        CalculateScreenSize();
    }

    public abstract int FindAreaOfPoint(Vector3 point);  

    public void CalculateScreenSize() {
        _windowWidth = Screen.width;
        _windowHeight = Screen.height;
    }

    public void ProjectPoints(){
        _points = new Vector3[AmountOfPoint];
        _projectionStrategy.ProjectPoints(_points, WindowWidth, WindowHeight);
		//  OFFSET FOR TRACKING
		_trackingStartingPointOffset = new Vector3(Mathf.Cos(360 / _points.Length / 2), - Mathf.Sin(360/_points.Length/2), 0);
	}

    //////
    ProjectionStrategy _projectionStrategy;
    Vector3[] _points;
	Vector3 _trackingStartingPointOffset;

	float _windowWidth = default;
    float _windowHeight = default;
    int _amountOfPoint = default;
}

//public class MatrixProjectionController: ScreenProjectionController {

//    public MatrixProjectionController(StupidMatrixProjectionStrategy strategy, int amountOfPoints): base(strategy, amountOfPoints)  {
//    }

//    public override int FindAreaOfPoint(Vector3 point){
//        return 0;
//    }
//    //  fills _points with positions according to the pattern 
//}

public class SunFlowerProjectionController: ScreenProjectionController { 
    public SunFlowerProjectionController(SunFlowerProjectionStrategy strategy, int amountOfPoints): base(strategy, amountOfPoints)  {
        _refToBaseStrat = strategy; 
    }

    //
    public override int FindAreaOfPoint(Vector3 point){
        _currentRadius = (point - _refToBaseStrat.DiskCenter).magnitude;
        if (_currentRadius < _refToBaseStrat.DiskRadius)
            return 0;
        _nullGradPoint = new Vector3(_refToBaseStrat.DiskCenter.x - _currentRadius, _refToBaseStrat.DiskCenter.y, 0);
        //Debug.Log($"NULL GRAD POINT = {_nullGradPoint}");
		//_nullGradPoint = new Vector3(Mathf.Cos(-_refToBaseStrat.StepRad/2) * _currentRadius, Mathf.Sin(-_refToBaseStrat.StepRad / 2), 0);

		//  number chord / 2r = sin(a/2) -> a = 2 * arcsin(chord/2r)


		//  chord / 2r = sin(a/2) -->> a = 2 * arcsin(chord/2r) -->> + offset in rads -->> area number = a/step grad [-3;3] 
		//  --> current rad/rad pro step+offset
		//  180 * Mathf.Deg2Rad * _sinSignReversed -->> increased angle to become value of basic states [0;8]
		_sinSignReversed = Mathf.Sign(_nullGradPoint.y - point.y);
        _currentAreaNumber = (int)((2 * Mathf.Asin((point - _nullGradPoint).magnitude / (2 * _currentRadius)) + 180 * Mathf.Deg2Rad * _sinSignReversed) / (_refToBaseStrat.StepRad) * _sinSignReversed) + 1;
        //_currentAreaNumber = (int)((2 * Mathf.Asin(((point - _nullGradPoint).magnitude / 2 / _currentRadius)) + (180 - _refToBaseStrat.StepGrad) * Mathf.Sign(_nullGradPoint.y - point.y) * Mathf.Deg2Rad) / (_refToBaseStrat.StepRad)*Mathf.Sign(_nullGradPoint.y - point.y)) + 1;
        //Debug.Log($"Current radius = {_currentRadius}, null grad point = {_nullGradPoint}, chord = {(point -_nullGradPoint).magnitude}");
        return _currentAreaNumber;
    }

    SunFlowerProjectionStrategy _refToBaseStrat;
    Vector3 _nullGradPoint;
    
    float _currentRadius;
    float _sinSignReversed;
    int _currentAreaNumber;
}

public abstract class ProjectionStrategy { 
    public abstract void ProjectPoints(Vector3[] points, float useWidth, float useHeight);
}

//public class StupidMatrixProjectionStrategy: ProjectionStrategy {
//    public StupidMatrixProjectionStrategy(char[][] sourcePattern){
//        _pattern = new char[sourcePattern.Length][];
//        for (int i = 0; i < sourcePattern.Length; ++i)
//            _pattern[i] = new char[sourcePattern[i].Length];
//        Array.Copy(sourcePattern, _pattern, _pattern.Length);
//    }

//    public override void ProjectPoints(Vector3[] points, float useWidth, float useHeight)
//    {
//        float height = useHeight / (_pattern.Length + 1);
//        float width = 0f;
//        for (int i = 0; i < _pattern.Length; ++i)
//            for (int y = 0; y < _pattern[i].Length; ++y)
//            {
//                width = useWidth / (_pattern[i].Length + 1);
//                if (_pattern[i][y] == 'x')
//                    points[i * _pattern.Length + y] = new Vector3(width * y, height * i);
//            }
//    }
//    char[][] _pattern;

//}

public class SunFlowerProjectionStrategy: ProjectionStrategy {
    public Vector3 DiskCenter => _diskCenter;   //  necessary for finding current area
    public float DiskRadius => _diskRadius;
    public float PetalAreaRadius => _petalAreaRadius;
    public float StepRad => _stepRad; //  necessary for finding current area
    public float StepGrad => _stepGrad; //  necessary for finding current area
    public SunFlowerProjectionStrategy(float centerToPetalsInSpaceRatio){
        _screenDiskRatio = centerToPetalsInSpaceRatio;

    }
    
    public override void ProjectPoints(Vector3[] points, float useWidth, float useHeight){
        _stepGrad = 360.0f / (points.Length - 1);
        _stepRad = _stepGrad * Mathf.Deg2Rad; // convert to radians
        Debug.Log($"Step grad = {_stepRad}");
        var radiusToPetalBoundings = Mathf.Min(useWidth * _screenDiskRatio / 2, useHeight *_screenDiskRatio/2);
        _diskCenter = new Vector3(useWidth / 2, useHeight / 2);
        Debug.Log($"Radius to petal boundings = {radiusToPetalBoundings}");
        //var polygonizedDiskCorner = 180 * (points.Length - 3)/(points.Length - 1);
        //
        _petalAreaRadius = Mathf.Abs(radiusToPetalBoundings * Mathf.Sin(_stepRad / 2));
        Debug.Log($"Petal radius = {_petalAreaRadius}");
        Debug.Log($"Disk center = {_diskCenter}");
        var sectorArea = radiusToPetalBoundings * radiusToPetalBoundings * Mathf.Sin(_stepRad) / 2;
        float x, y, radiusToPoint = (sectorArea / _petalAreaRadius);
        //  placing points
        points[0] = new Vector3(_diskCenter.x, _diskCenter.y, 0); //center point
        Debug.Log($"Radius to Point = {radiusToPoint}");
        for (int i = 0; i < points.Length - 1; ++i){
            x = Mathf.Cos(_stepRad * i);
            y = Mathf.Sin(_stepRad * i);
            points[i + 1] = new Vector3(_diskCenter.x + x * radiusToPoint, _diskCenter.y + y * radiusToPoint, 0);
        }
        _diskRadius = radiusToPoint - PetalAreaRadius;
        Debug.Log($"Disk radius = {_diskRadius}");
        for (int i = 0; i < points.Length; ++i)
            Debug.Log($"Area of screen #{i} have coordinate = {points[i]}");
    }

    Vector3 _diskCenter = new();
    
    float _screenDiskRatio = default;
    float _diskRadius = default;
    float _petalAreaRadius = default;
    float _stepRad = default;
    float _stepGrad = default;
}

//  класс данных с унифицированным доступом к радиусам зон проецкии для подсолнуховой стратегии, учесть то, что вороной строится без учета радиусов внешнем классе
//  радиус должен испоьзоваться для проверки перехода в новую зону, стойку
//  стратегия с вороной должна вычислять зоны по положению точек, а учловие для перехода не по заданной длине 
