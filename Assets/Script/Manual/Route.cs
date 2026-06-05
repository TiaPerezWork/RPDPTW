using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Manual {
	public class Route {
		private List<Location> locationList;

		public Route (Location location)
		{
			locationList = new List<Location> ();
			locationList.Add (location);
			locationList.Add (location);
		}

		public Route(Route route) {
			locationList = new List<Location> ();

			foreach (Location location in route.locationList) 
				locationList.Add (location);
		}

		public float GetCost(VehicleType vehicleType) {
			int capacity = 0;
			capacity = vehicleType.GetCapacity ();
			float cost = 0;
			float time = 0;
			int load = 0;

			for (int i = 0; i < locationList.Count - 1; i++) {
				Location location = locationList [i];
				float distance = location.GetDistance (locationList [i + 1]);
				time += distance;
				cost += distance;

				if (i >= 1) {
					Request request = location.GetRequest ();
					float penalty = 100;
					int requestLoad = request.GetLoad ();

					switch (location.GetLocationType ()) {
					case LocationType.PickUp:
						time = Mathf.Max (time, request.GetPickUpBegin ());	

						if (time > request.GetPickupEnd ())
							cost += penalty;

						load += requestLoad;

						if (load > capacity) cost += penalty;

						break;
					case LocationType.Deliver:
						time = Mathf.Max (time, request.GetDeliverBegin ());

						if (time > request.GetDeliverEnd ()) 
							cost += penalty;

						load -= request.GetLoad ();
						break;
					}

					time += requestLoad;
				}
			}

			return cost;
		}

		public bool Remove (Request request)
		{
			int removeCount = 0;

			for (int i = 0; i < locationList.Count; i++)
				if (locationList [i].GetRequest() == request) {
					locationList.RemoveAt (i);
					removeCount++;
					i--;

					if (removeCount == 2)
						return true;
				}

			return false;
		}

		public void Insert(Location pickUpLocation, int pickupLocationIndex, Location deliverLocation, int deliverLocationIndex) {
			locationList.Insert (pickupLocationIndex, pickUpLocation);
			locationList.Insert (deliverLocationIndex, deliverLocation);
		}

		public List<Location> GetLocationList ()
		{
			return locationList;
		}

		public string GetLog() {
			string log = "";

			for (int i = 0; i < locationList.Count; i++) {
				log += " " + locationList[i].GetShortLog ();
			}

			return log;
		}
	}
}