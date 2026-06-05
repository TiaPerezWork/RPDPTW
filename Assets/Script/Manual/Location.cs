using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Manual {
	public class Location {
		private Request request;
		private LocationType locationType;
		private Vector2 position;
		private Depot depot;

		public Location(Request request, LocationType locationType, int x, int y) {
			this.request = request;
			this.locationType = locationType;
			position = new Vector2 (x, y);
		}

		public Location(int x, int y) {
			position = new Vector2 (x, y);
		}

		public void SetDepot(Depot depot) {
			this.depot = depot;
		}

		public float GetDistance(Location location) {
			return Vector3.Distance (position, location.position);
		}

		public Request GetRequest() {
			return request;
		}

		public LocationType GetLocationType() {
			return locationType;
		}

		public string GetLog() {
			return "(" + position.x + ", " + position.y + ")";
		}

		public string GetShortLog() {
			Manager manager = Manager.Instance;
			string log = "";

			if (depot != null)
				log += "D-" + manager.GetIndex (depot);
			else {
				log += "R-" + manager.GetIndex(request);

				switch (locationType) {
				case LocationType.PickUp:
					log += "-P";
					break;
				case LocationType.Deliver:
					log += "-D";
					break;
				}
			}

			return log;
		}
	}
}