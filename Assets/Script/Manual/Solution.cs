using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Manual {
	public class Solution {
		private List<Request> requestList;
		private List<Depot> depotList;
		private float cost;

		public Solution (List<Request> requestList, List<Depot> depotList)
		{
			SetRequestList (requestList);
			this.depotList = depotList;
			Update ();
		}

		public Solution(Solution solution)
		{
			depotList = new List<Depot>();

			foreach (Depot depot in solution.depotList) 
				depotList.Add (new Depot (depot));

			SetRequestList (solution.requestList);
			this.cost = solution.cost;
		}

		private void SetRequestList(List<Request> requestList) {
			this.requestList = new List<Request> (requestList);
		}

		public void Update ()
		{
			cost = requestList.Count * 100;

			foreach (Depot depot in depotList) cost += depot.GetCost();
		}

		public int GetCount() {
			return requestList.Count;
		}

		public List<Request> GetAssignedRequestList() {
			List<Request> assignedRequestList = new List<Request> (Manager.Instance.GetRequestList());

			foreach (Request request in this.requestList) 
				assignedRequestList.Remove (request);

			return assignedRequestList;
		}

		public void RemoveRequest(Request request) {
			foreach (Depot depot in depotList) 
				if (depot.Remove (request))
					break;

			requestList.Add (request);
		}

		public List<Request> GetRequestList() {
			return requestList;
		}

		public float GetCost() {
			return cost;
		}

		public List<Vehicle> GetVehicleList() {
			List<Vehicle> vehicleList = new List<Vehicle> ();

			foreach (Depot depot in depotList) 
				foreach (Vehicle vehicle in depot.GetVehicleList()) 
					vehicleList.Add (vehicle);

			return vehicleList;
		}

		public string GetLog() {
			string log = "\n\tUnassigned request:";

			foreach (Request request in requestList)
				log += " " + Manager.Instance.GetIndex (request);

			log += "\n\tAssigned request:";
			List<Request> assignedRequestList = GetAssignedRequestList ();

			foreach (Request request in assignedRequestList)
				log += " " + Manager.Instance.GetIndex (request);

			log += "\n\tDepot list:";

			for (int i = 0; i < depotList.Count; i++) 
				log += "\n\t\t" + i + "" +
					"\n" + depotList[i].GetFinalLog ();

			return log;
		}

		public int GetIndex(Route route, out int vehicleIndex) {
			for (int i = 0; i < depotList.Count; i++) {
				vehicleIndex = depotList [i].GetIndex (route);

				if (vehicleIndex >= 0) {
					return i;
				}
			}

			vehicleIndex = -1;
			return -1;
		}
	}
}