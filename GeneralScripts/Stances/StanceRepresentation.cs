using UnityEngine;
using UnityEngine.UI;
public class StanceRepresentation: MonoBehaviour{
    [SerializeField]
    Sprite Prefab;
    public  void Initialize(ScreenAreaProjector projector){ 
        _projector = projector;
        _projector.ProjectAreas(Prefab, this.transform);
    }

    private ScreenAreaProjector _projector;
}

//  view
public abstract class ScreenAreaProjector
{
    public ScreenProjectionController PointsProjector => _pointsProjector;
    public ScreenAreaProjector(ScreenProjectionController projetor)
    {
        _pointsProjector = projetor;
    }
    public abstract void ProjectAreas(Sprite prefab, Transform pt);

    ScreenProjectionController _pointsProjector;
}

//public class VoronoiAreaProjector: ScreenAreaProjector{
//    public VoronoiAreaProjector(MatrixProjectionController projector) : base(projector){}
//    public override void ProjectPoints() { }
//}

public class SunFlowerAreaProjector : ScreenAreaProjector
{
    public SunFlowerAreaProjector(SunFlowerProjectionController projector) : base(projector) {
        _refToBase = projector.ProjectionStrategy as SunFlowerProjectionStrategy;
    }

    public override void ProjectAreas(Sprite prefab, Transform pt)
    {
        var points = PointsProjector.Points;
        for (int i = 0; i < points.Length; ++i){
            var circle = new GameObject();
            var sr = circle.AddComponent<UnityEngine.UI.Image>();
            sr.sprite = prefab;
            circle.transform.SetParent(pt);
            RectTransform rt = circle.GetComponent<RectTransform>();
            rt.anchoredPosition = points[i] / rt.sizeDelta;
            if(i == 0)
                rt.localScale = new Vector3(_refToBase.DiskRadius * 2, _refToBase.DiskRadius * 2, 0) / rt.sizeDelta;
            else 
                rt.localScale = new Vector3(_refToBase.PetalAreaRadius * 2, _refToBase.PetalAreaRadius * 2, 0) / rt.sizeDelta;
        }


    }
    private SunFlowerProjectionStrategy _refToBase;
}