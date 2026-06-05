using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Manager {
	public class InsertOption {
		private int pickupIndex;
		private int deliverIndex;
		private float cost;
		private Route route;

		public InsertOption(float cost, Route route, int pickupIndex, int deliverIndex) {
			this.cost = cost;
			this.route = route;
			this.pickupIndex = pickupIndex;
			this.deliverIndex = deliverIndex;
		}

		public float GetCost() {
			return cost;
		}

		public void Insert(Request request, out DrawData drawData) {
			Location pickUpLocation = request.GetPickupLocation ();
			pickUpLocation.TurnGreen ();
			Location deliverLocation = request.GetDeliverLocation ();
			deliverLocation.TurnGreen ();
			route.Insert (pickUpLocation, pickupIndex, deliverLocation, deliverIndex);
			drawData = new DrawData (request, route);
		}
	}
}