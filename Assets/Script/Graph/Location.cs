using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Graph {
	public class Location {
		private Request request;
		private LocationType locationType;
		private Vector2 position;

		public Location(Request request, LocationType locationType) {
			this.request = request;
			this.locationType = locationType;
			SetPosition ();
		}

		public Location() {
			SetPosition ();
		}

		private float GetRandom() {
			float max = 30;
			return UnityEngine.Random.Range (-max, max);
		}

		private void SetPosition() {
			position = new Vector2 (GetRandom (), GetRandom ());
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
	}
}