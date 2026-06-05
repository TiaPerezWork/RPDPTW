using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Manager {
	public class Request
	{
		private Location pickUpLocation;
		private Location deliverLocation;
		private int load;
		private TimeWindow pickUpTimeWindow;
		private TimeWindow deliverTimeWindow;
		private float serviceTime;
		private VehicleType vehicleType;

		public Request (
			Location pickupLocation, 
			Location deliverLocation, 
			TimeWindow pickupTimeWindow, 
			TimeWindow deliverTimeWindow, 
			int load, 
			float serviceTime, 
			VehicleType vehicleType)
		{
			this.pickUpLocation = pickupLocation;
			this.deliverLocation = deliverLocation;
			this.load = load;
			this.pickUpTimeWindow = pickupTimeWindow;
			this.deliverTimeWindow = deliverTimeWindow;
			this.serviceTime = serviceTime;
			pickupLocation.SetPickUpRequest (this);
			deliverLocation.SetDeliverRequest (this);
			this.vehicleType = vehicleType;
		}

		public float GetPickupTimeBegin ()
		{
			if (pickUpTimeWindow == null)
				return 0;
			
			return pickUpTimeWindow.GetBegin ();
		}

		public float GetDeliverTimeBegin ()
		{
			if (deliverTimeWindow == null)
				return 0;

			return deliverTimeWindow.GetBegin ();
		}

		public float GetServiceTime ()
		{
			return serviceTime;
		}

		public int GetLoad ()
		{
			return load;
		}

		public Location GetPickupLocation ()
		{
			return pickUpLocation;
		}

		public Location GetDeliverLocation ()
		{
			return deliverLocation;
		}

		public float GetPickupEnd ()
		{
			if (pickUpTimeWindow == null)
				return int.MaxValue;
			
			return pickUpTimeWindow.GetEnd ();
		}

		public float GetDeliverEnd ()
		{
			if (deliverTimeWindow == null)
				return int.MaxValue;

			return deliverTimeWindow.GetEnd ();
		}

		public VehicleType GetVehicleType() {
			return vehicleType;
		}

		public string GetString() {
			string pickUpTimeWindowString = "null";
			string deliverTimeWindowString = "null";

			if (pickUpTimeWindow != null) {
				pickUpTimeWindowString = pickUpTimeWindow.GetString ();
				deliverTimeWindowString = deliverTimeWindow.GetString ();
			}

			string vehicleTypeString = "any";

			if (vehicleType != null)
				vehicleTypeString = vehicleType.GetName();

			return "Pick up: " + pickUpTimeWindowString + "\n" +
				"Deliver: " + deliverTimeWindowString + "\n" +
				"Load: " + load + "\n" +
				"Service time: " + load + "\n" +
				"Vehicle type: " + vehicleTypeString;
		}

		public void Fade() {
			pickUpLocation.Fade ();
			deliverLocation.Fade ();
		}

		public void Normal() {
			pickUpLocation.Normal ();
			deliverLocation.Normal ();
		}

		public void HighLight() {
			pickUpLocation.HighLightPickUp ();
			deliverLocation.HighLightDeliver();
		}

		public void TurnRed() {
			pickUpLocation.TurnRed ();
			deliverLocation.TurnRed ();
		}

		public float GetRelate(Request request) {
			return pickUpLocation.GetDistance (request.pickUpLocation) +
				deliverLocation.GetDistance (request.deliverLocation) +
				pickUpTimeWindow.GetRelate (request.pickUpTimeWindow) +
				deliverTimeWindow.GetRelate (request.deliverTimeWindow);
		}
	}
}