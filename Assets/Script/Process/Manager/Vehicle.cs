using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Manager {
	public class Vehicle
	{
		private VehicleType vehicleType;
		private Route route;

		public Vehicle(VehicleType vehicleType, Location location, bool isOpen) {
			this.vehicleType = vehicleType;
			route = new Route (location);

			if (!isOpen)
				route.Add ();
			else {
				switch (Random.Range (0, 2)) {
				case 1:
					route.Add ();
					break;
				}
			}
		}

		public Vehicle(Vehicle vehicle) {
			vehicleType = vehicle.vehicleType;
			route = new Route (vehicle.route);
		}

		public float GetCost() {
			return route.GetCost (vehicleType);
		}

		public bool Remove(Request request) {
			return route.Remove (request);
		}

		public VehicleType GetVehicleType() {
			return vehicleType;
		}

		public Route GetRoute() {
			return route;
		}

		public string GetString() {
			string resultString = "";

			if (vehicleType != null) resultString += vehicleType.GetString ();

			resultString += "Route cost: " + GetCost();
			return resultString;
		}

		public void HighLight() {
			route.HighLight ();
		}
	}
}