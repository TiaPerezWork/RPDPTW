using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Manager {
	public class Route
	{
		private List<Location> locationList;

		public Route (Location location)
		{
			locationList = new List<Location> ();
			locationList.Add (location);
		}

		public Route(Route route) {
			locationList = new List<Location> ();

			foreach (Location location in route.locationList) 
				locationList.Add (location);
		}

		public List<Location> GetLocationList ()
		{
			return locationList;
		}

		public bool Remove (Request request)
		{
			int removeCount = 0;

			for (int i = 0; i < locationList.Count; i++)
				if (locationList [i].CompareRequest (request)) {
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

		public float GetCost(VehicleType vehicleType) {
			int capacity = 0;

			if (vehicleType != null)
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

					switch (location.GetLocationType ()) {
					case LocationType.PickUp:
						time = Mathf.Max (time, request.GetPickupTimeBegin ());	

						if (time > request.GetPickupEnd ())
							cost += penalty;

						load += request.GetLoad ();

						if (load > capacity) cost += penalty;

						break;
					case LocationType.Deliver:
						time = Mathf.Max (time, request.GetDeliverTimeBegin ());

						if (time > request.GetDeliverEnd ()) 
							cost += penalty;

						load -= request.GetLoad ();
						break;
					}

					time += request.GetServiceTime ();
				}
			}

			return cost;
		}

		public int GetCount() {
			return locationList.Count;
		}

		public void Add() {
			locationList.Add (locationList[0]);
		}

		public void HighLight() {
			foreach (Location location in locationList)
				location.HighLight ();
		}
	}
}