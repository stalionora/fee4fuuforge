using UnityEngine;

public class KatanaGuidance: MonoBehaviour{
    [SerializeField]
    CharStanceController _weaponController;
	[SerializeField]
	private Vector3[] Positions;

	//public KatanaGuidance(BasicStance[] bs = null) {
	public void Start() {
        //if(bs != null) {
        //    var stances = new StanceState[bs.Length];
        //    //var positions = new Vector3[bs.Length];
        //    for(int i = 0; i < bs.Length; ++i) {
        //        //stances[i] == new StanceState();
        //        //CharStanceController.InitializeWeapon(stances,positions);
        //    }
        //}
        //else {
            _stances = new StanceState[8] {
            new Katana.StanceCenter(),
            new Katana.StanceRight(),
            new Katana.StanceUpRight(),
            new Katana.StanceUp(),
            new Katana.StanceUpLeft(),
            new Katana.StanceLeft(),
            new Katana.StanceDownLeft(),
            new Katana.StanceDownRight()
            };
            //Vector3[] positions = new Vector3[9];
            _weaponController.InitializeWeapon(_stances, Positions);
		//}
    }

    private ScreenProjectionController _projectionController;
    private StanceState[] _stances;
}

namespace Katana {
    public class StanceCenter : StanceState {
		public StanceCenter() : base(BasicStance.center) { }

		public override BasicStance Enter(FSMStanceContext contxt) {
            Debug.Log("Entering Center BasicStance");
            //contxt.ItemController.SetMove()
			return BasicStance.center;
        }

        public override void Exit() {
            Debug.Log("Exiting Center BasicStance");
        }
    }
    
    public class StanceRight : StanceState {
		public StanceRight() : base(BasicStance.Right) { }

		public override BasicStance Enter(FSMStanceContext contxt) {
            Debug.Log("Entering Right BasicStance");
            return BasicStance.Right;
        }
        public override void Exit() {
            Debug.Log("Exiting Right BasicStance");
        }
    }
    
    public class StanceUpRight : StanceState {
		public StanceUpRight() : base(BasicStance.UpRight) { }

        public override BasicStance Enter(FSMStanceContext contxt) {
            Debug.Log("Entering UpRight BasicStance");
            return BasicStance.UpRight;
        }
        public override void Exit() {
            Debug.Log("Exiting UpRight BasicStance");
        }
    }
    
    public class StanceUp : StanceState {
		public StanceUp() : base(BasicStance.Up) { }

        public override BasicStance Enter(FSMStanceContext contxt) {
            Debug.Log("Entering Up BasicStance");
            return BasicStance.Up;
        }
        public override void Exit() {
            Debug.Log("Exiting Up BasicStance");
        }
	}
    
    public class StanceUpLeft : StanceState {
		public StanceUpLeft() : base(BasicStance.UpLeft) { }

        public override BasicStance Enter(FSMStanceContext contxt) {
            Debug.Log("Entering UpLeft BasicStance");
            return BasicStance.UpLeft;
        }
        public override void Exit() {
            Debug.Log("Exiting UpLeft BasicStance");
        }
	}
    
    public class StanceLeft : StanceState {
		public StanceLeft() : base(BasicStance.Left) { }

        public override BasicStance Enter(FSMStanceContext contxt) {
            Debug.Log("Entering Left BasicStance");
            return BasicStance.Left;
        }
        public override void Exit() {
            Debug.Log("Exiting Left BasicStance");
        }
	}
    
    public class StanceDownLeft : StanceState {
		public StanceDownLeft() : base(BasicStance.DownLeft) { }

        public override BasicStance Enter(FSMStanceContext contxt) {
            Debug.Log("Entering DownLeft BasicStance");
            return BasicStance.DownLeft;
        }
        public override void Exit() {
            Debug.Log("Exiting DownLeft BasicStance");
        }
    }
    
    public class StanceDown : StanceState {
		public StanceDown() : base(BasicStance.Down) { }

        public override BasicStance Enter(FSMStanceContext contxt) {
            Debug.Log("Entering Down BasicStance");
            return BasicStance.Down;
        }
        public override void Exit() {
            Debug.Log("Exiting Down BasicStance");
        }
    }
    
    public class StanceDownRight : StanceState {
		public StanceDownRight() : base(BasicStance.DownRight) { }

        public override BasicStance Enter(FSMStanceContext contxt) {
            Debug.Log("Entering DownRight BasicStance");
            return BasicStance.DownRight;
        }
        public override void Exit() {
            Debug.Log("Exiting DownRight BasicStance");
        }
	}
}