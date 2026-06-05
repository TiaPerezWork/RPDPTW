using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Process.Manager;

namespace Process.Canvas.Solve {
	public class Detail : MonoBehaviour {
		[SerializeField] private Text text;

		private void SetActive(bool active) {
			gameObject.SetActive (active);
		}

		private void Show() {
			SetActive (true);
		}

		public void ShowRequest(Request request) {
			text.text = request.GetString();
			Show ();
		}

		public void Hide() {
			SetActive (false);
		}

		public void ShowVehicle(Vehicle vehicle) {
			Show ();
			text.text = vehicle.GetString ();
		}

		public void ShowDepot(Process.Manager.Solution.Depot depot) {
			Show ();
			text.text = depot.GetString ();
		}
	}
}