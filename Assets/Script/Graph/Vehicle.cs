using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Graph {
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
	}
}