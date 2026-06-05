using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Graph {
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

		public List<Request> GetAssignedRequestList(List<Request> requestList) {
			List<Request> assignedRequestList = new List<Request> (requestList);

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
	}
}