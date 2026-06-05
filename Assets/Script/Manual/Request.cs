using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Manual {
	public class Request {
		private Location pickUpLocation;
		private Location deliverLocation;
		private int load;
		private TimeWindow pickUpTimeWindow;
		private TimeWindow deliverTimeWindow;
		private VehicleType vehicleType;

		public Request (
			VehicleType vehicleType, 
			int pickUpX, 
			int pickUpY, 
			int deliverX, 
			int deliverY, 
			int pickUpBegin, 
			int pickUpEnd,
			int deliverBegin,
			int deliverEnd,
			int load
		)
		{
			pickUpLocation = new Location(this, LocationType.PickUp, pickUpX, pickUpY);
			deliverLocation = new Location(this, LocationType.Deliver, deliverX, deliverY);
			this.load = load;

			pickUpTimeWindow = new TimeWindow (
				pickUpBegin,
				pickUpEnd
			);

			deliverTimeWindow = new TimeWindow (
				deliverBegin,
				deliverEnd
			);

			this.vehicleType = vehicleType;
		}

		public float GetPickUpBegin ()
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

		public string GetLog() {
			return "\t\tVehicle type: " + vehicleType.GetCapacity () + "\n" +
     			"\t\tLocation: " + pickUpLocation.GetLog () + " - " + deliverLocation.GetLog () + "\n" +
         		"\t\tTime window: " + pickUpTimeWindow.GetLog () + " - " + deliverTimeWindow.GetLog () + "\n" +
         		"\t\tLoad: " + load;
		}

		public float GetRelate(Request request) {
			return pickUpLocation.GetDistance (request.pickUpLocation) +
				deliverLocation.GetDistance (request.deliverLocation) +
				pickUpTimeWindow.GetRelate (request.pickUpTimeWindow) +
				deliverTimeWindow.GetRelate (request.deliverTimeWindow);
		}
	}
}