using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Process.Manager;

namespace Process {
	public class Depot : MonoBehaviour {
		[SerializeField] private Location location;
		[SerializeField] private SpriteRenderer spriteRenderer;

		private List<Vehicle> vehicleList;

		private void Awake() {
			vehicleList = new List<Vehicle> ();
		}

		private float GetRandom(float max) {
			return UnityEngine.Random.Range (-max, max);
		}

		private Color GetColor(float a) {
			return new Color (0, 0, 0, a/250);
		}

		public void Random(float maxDistance, int maxCount, int[] vehicleTypeCountArray, List<VehicleType> vehicleTypeList, bool needType, bool isOpen) {
			gameObject.SetActive (true);
			transform.position = new Vector2 (GetRandom (maxDistance), GetRandom (maxDistance));

			for (int i = 0; i < maxCount; i++) {
				VehicleType vehicleType = null;

				if (vehicleTypeList.Count > 0) {
					if (!needType)
						vehicleType = vehicleTypeList [UnityEngine.Random.Range (0, vehicleTypeList.Count)];
					else {
						List<VehicleType> needVehicleTypeList = new List<VehicleType> ();

						for (int j = 0; j < vehicleTypeCountArray.Length; j++)
							if (vehicleTypeCountArray [j] > 0)
								needVehicleTypeList.Add (vehicleTypeList [j]);
						
						vehicleType = needVehicleTypeList [UnityEngine.Random.Range (0, needVehicleTypeList.Count)];

						for (int j = 0; j < vehicleTypeList.Count; j++)
							if (vehicleTypeList [j] == vehicleType) {
								vehicleTypeCountArray [j]--;
								break;
							}
					}
				}

				vehicleList.Add (new Vehicle (vehicleType, location, isOpen));
			}
		}

		public List<Vehicle> GetVehicleList() {
			return vehicleList;
		}

		public void Destroy() {
			Destroy (gameObject);
		}

		public void Fade() {
			spriteRenderer.color = GetColor(10);
		}

		public void Normal() {
			spriteRenderer.color = GetColor(255);
		}
	}
}