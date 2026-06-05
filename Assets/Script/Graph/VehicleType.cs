using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Graph {
	public class VehicleType {
		private int capacity;

		public VehicleType(int capacity) {
			this.capacity = capacity;
		}

		public int GetCapacity() {
			return capacity;
		}
	}
}