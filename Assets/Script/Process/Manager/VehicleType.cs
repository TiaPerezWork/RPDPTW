using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Manager {
	public class VehicleType {
		private int capacity;
		private string name;

		public VehicleType(string name, int capacity) {
			this.name = name;
			this.capacity = capacity;
		}

		public int GetCapacity() {
			return capacity;
		}

		public string GetName() {
			return name;
		}

		public string GetString() {
			return "Vehicle type: " + name + "\n" +
				"Capacity: " + capacity + "\n";
		}
	}
}