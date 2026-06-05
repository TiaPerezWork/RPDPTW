using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Graph {
	public class Depot {
		private Location location;
		private List<Vehicle> vehicleList;

		public Depot(int count, int[] countArray, List<VehicleType> lookVehicleTypeList) {
			location = new Location();
			vehicleList = new List<Vehicle> ();

			for (int i = 0; i < count; i++) {
				VehicleType vehicleType = null;
				List<VehicleType> needVehicleTypeList = new List<VehicleType> ();

				for (int j = 0; j < countArray.Length; j++)
					if (countArray [j] > 0)
						needVehicleTypeList.Add (lookVehicleTypeList [j]);
				
				vehicleType = needVehicleTypeList [UnityEngine.Random.Range (0, needVehicleTypeList.Count)];

				for (int j = 0; j < lookVehicleTypeList.Count; j++)
					if (lookVehicleTypeList [j] == vehicleType) {
						countArray [j]--;
						break;
					}

				vehicleList.Add (new Vehicle (vehicleType, location));
			}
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
	}
}