using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Graph {
	public class Request {
		private Location pickUpLocation;
		private Location deliverLocation;
		private int load;
		private TimeWindow pickUpTimeWindow;
		private TimeWindow deliverTimeWindow;
		private VehicleType vehicleType;

		public Request (VehicleType vehicleType)
		{
			pickUpLocation = new Location(this, LocationType.PickUp);
			deliverLocation = new Location(this, LocationType.Deliver);
			load = Random.Range (0, 11);
			float distance = 30 * 2 * Mathf.Sqrt (2);
			float pickUp = UnityEngine.Random.Range (0, distance);
			float deliver = pickUp + GetRandom (distance);

			pickUpTimeWindow = new TimeWindow (
				pickUp,
				pickUp + distance
			);

			deliverTimeWindow = new TimeWindow (
				deliver,
				deliver + distance
			);

			this.vehicleType = vehicleType;
		}

		private float GetRandom(float distance) {
			return UnityEngine.Random.Range (0, distance * 5);
		}

		public float GetPickupTimeBegin ()
		{
			return pickUpTimeWindow.GetBegin ();
		}

		public float GetPickupEnd ()
		{
			return pickUpTimeWindow.GetEnd ();
		}

		public int GetLoad() {
			return load;
		}

		public float GetDeliverBegin() {
			return deliverTimeWindow.GetBegin ();
		}

		public float GetDeliverEnd() {
			return deliverTimeWindow.GetEnd();
		}

		public Location GetPickupLocation ()
		{
			return pickUpLocation;
		}

		public Location GetDeliverLocation ()
		{
			return deliverLocation;
		}

		public VehicleType GetVehicleType() {
			return vehicleType;
		}

		public float GetRelate(Request request) {
			return pickUpLocation.GetDistance (request.pickUpLocation) +
				deliverLocation.GetDistance (request.deliverLocation) +
				pickUpTimeWindow.GetRelate (request.pickUpTimeWindow) +
				deliverTimeWindow.GetRelate (request.deliverTimeWindow);
		}
	}
}