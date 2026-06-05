using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Manager.Solution {
	public class Depot {
		private List<Vehicle> vehicleList;
		private Process.Depot depot;

		public Depot(List<Vehicle> vehicleList, Process.Depot depot) {
			this.vehicleList = vehicleList;
			this.depot = depot;
		}

		public Depot(Depot depot) {
			vehicleList = new List<Vehicle> ();

			foreach (Vehicle vehicle in depot.vehicleList) 
				vehicleList.Add (new Vehicle (vehicle));

			this.depot = depot.depot;
		}

		public float GetCost() {
			float cost = 0;

			foreach (Vehicle vehicle in vehicleList) {
				float vehicleCost = vehicle.GetCost ();
				cost += vehicleCost;
			}

			return cost;
		}

		public bool Remove(Request request) {
			foreach (Vehicle vehicle in vehicleList) 
				if (vehicle.Remove (request)) 
					return true;

			return false;
		}

		public List<Route> GetRouteList() {
			List<Route> routeList = new List<Route> ();

			foreach (Vehicle vehicle in vehicleList) 
				routeList.Add (vehicle.GetRoute());

			return routeList;
		}

		public List<Vehicle> GetVehicleList() {
			return vehicleList;
		}

		public Process.Depot GetDepot() {
			return depot;
		}

		public string GetString() {
			return "Vehicle count: " + vehicleList.Count + "\n" +
			"Cost: " + GetCost ();
		}
	}
}