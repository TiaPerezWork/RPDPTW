using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Manual {
	public class Depot {
		private Location location;
		private List<Vehicle> vehicleList;

		public Depot(Location location, List<Vehicle> vehicleList ) {
			this.location = location;
			this.vehicleList = vehicleList;
		}

		public Depot(Depot depot) {
			location = depot.location;
			vehicleList = new List<Vehicle> ();

			foreach (Vehicle vehicle in depot.vehicleList) 
				vehicleList.Add (new Vehicle (vehicle));
		}

		private float GetRandom() {
			float max = 30f;
			return UnityEngine.Random.Range (-max, max);
		}

		public float GetCost() {
			float cost = 0;

			foreach (Vehicle vehicle in vehicleList) {
				float vehicleCost = vehicle.GetCost ();
				cost += vehicleCost;
			}

			return cost;
		}

		public List<Vehicle> GetVehicleList() {
			return vehicleList;
		}

		public bool Remove(Request request) {
			foreach (Vehicle vehicle in vehicleList) 
				if (vehicle.Remove (request)) 
					return true;

			return false;
		}

		public string GetLog() {
			string log = "\t\tLocation: " + location.GetLog () + "\n\t\tVehicle list:";

			for (int i = 0; i < vehicleList.Count; i++)
				log += "\n\t\t" + i + ":\n" + vehicleList[i].GetLog();

			return log;
		}

		public string GetFinalLog() {
			string log = "\t\t\tLocation: " + location.GetLog () + "\n\t\t\tVehicle list:";

			for (int i = 0; i < vehicleList.Count; i++)
				log += "\n\t\t\t\t" + i + ":\n" + vehicleList[i].GetFinalLog();

			return log;
		}

		public int GetIndex(Route route) {
			for (int i = 0; i < vehicleList.Count; i++)
				if (vehicleList [i].GetRoute () == route)
					return i;

			return -1;
		}
	}
}