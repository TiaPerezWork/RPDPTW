using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Manual {
	public class Vehicle {
		private VehicleType vehicleType;
		private Route route;

		public Vehicle(VehicleType vehicleType, Location location) {
			this.vehicleType = vehicleType;
			route = new Route (location);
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

		public Route GetRoute() {
			return route;
		}

		public VehicleType GetVehicleType() {
			return vehicleType;
		}

		public string GetLog() {
			return "\t\t\tVehicle type: " + vehicleType.GetLog () + "\n" +
				"\t\t\tRoute:" + route.GetLog();
		}

		public string GetFinalLog() {
			return "\t\t\t\t\tVehicle type: " + vehicleType.GetLog () + "\n" +
				"\t\t\t\t\tRoute:" + route.GetLog();
		}
	}
}