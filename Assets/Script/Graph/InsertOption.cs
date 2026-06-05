using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Graph {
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

		public void Insert(Request request) {
			Location pickUpLocation = request.GetPickupLocation ();
			Location deliverLocation = request.GetDeliverLocation ();
			route.Insert (pickUpLocation, pickupIndex, deliverLocation, deliverIndex);
		}
	}
}