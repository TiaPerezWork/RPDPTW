using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Process.Manager;

namespace Process.Manager.Solution {
	public class Solution_ {
		private List<Depot> depotList;
		private List<Request> unassignedRequestList;
		private float cost;

		public Solution_ ()
		{
			SetUnassignedRequestList (RequestManager.Instance.GetRequestList());
			depotList = new List<Depot>();

			foreach (Process.Depot depot in DepotManager.Instance.GetDepotList()) 
				depotList.Add (new Depot (depot.GetVehicleList(), depot));

			Update ();
		}

		public Solution_ (Solution_ solution)
		{
			depotList = new List<Depot>();

			foreach (Depot depot in solution.depotList) 
				depotList.Add (new Depot (depot));

			SetUnassignedRequestList (solution.unassignedRequestList);
			this.cost = solution.cost;
		}

		private void SetUnassignedRequestList(List<Request> unassignedRequestList) {
			this.unassignedRequestList = new List<Request> (unassignedRequestList);
		}

		private List<Request> GetRequestList() {
			return RequestManager.Instance.GetRequestList ();
		}

		public void Update ()
		{
			cost = unassignedRequestList.Count * 100;

			foreach (Depot depot in depotList) cost += depot.GetCost();
		}

		public List<Request> GetAssignedRequestList() {
			List<Request> assignedRequestList = new List<Request> (GetRequestList());

			foreach (Request request in unassignedRequestList) 
				assignedRequestList.Remove (request);

			return assignedRequestList;
		}

		public void RemoveRequest(Request request) {
			foreach (Depot depot in depotList) 
				if (depot.Remove (request))
					break;

			unassignedRequestList.Add (request);
		}

		public float GetCost() {
			return cost;
		}

		public List<Request> GetUnassignedRequestList() {
			return unassignedRequestList;
		}

		public void ClearUnassignedRequestList() {
			unassignedRequestList.Clear ();
		}

		public int GetCount() {
			return unassignedRequestList.Count;
		}

		public bool HaveAssignedRequest() {
			return unassignedRequestList.Count < GetRequestList().Count;
		}

		public List<Route> GetRouteList() {
			List<Route> routeList = new List<Route> ();

			foreach (Depot depot in depotList) 
				foreach (Route route in depot.GetRouteList()) 
					routeList.Add (route);

			return routeList;
		}

		public List<Vehicle> GetVehicleList() {
			List<Vehicle> vehicleList = new List<Vehicle> ();

			foreach (Depot depot in depotList) 
				foreach (Vehicle vehicle in depot.GetVehicleList()) 
					vehicleList.Add (vehicle);

			return vehicleList;
		}

		public List<Depot> GetDepotList() {
			return depotList;
		}

		public Depot GetDepot(int index) {
			return depotList [index];
		}
	}
}