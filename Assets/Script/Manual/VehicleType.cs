using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Manual {
	public class VehicleType {
		private int capacity;

		public VehicleType(int capacity) {
			this.capacity = capacity;
		}

		public int GetCapacity() {
			return capacity;
		}

		public string GetLog() {
			return capacity.ToString ();
		}
	}
}