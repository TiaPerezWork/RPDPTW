using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process {
	public class DepotManager : MonoBehaviour {
		public static DepotManager Instance;

		private List<Depot> depotList;

		private void Awake() {
			Instance = this;
			depotList = new List<Depot> ();
		}

		public void Add(Depot depot) {
			depotList.Add (depot);
		}

		public List<Depot> GetDepotList() {
			return depotList;
		}

		public void Fade() {
			foreach (Depot depot in depotList) 
				depot.Fade ();
		}

		public void Normal() {
			foreach (Depot depot in depotList) 
				depot.Normal ();
		}

		public void HighLight(Process.Manager.Solution.Depot highLightDepot) {
			foreach (Depot depot in depotList) 
				if (depot != highLightDepot.GetDepot()) 
					depot.Fade ();
		}
	}
}