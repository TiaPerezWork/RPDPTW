using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Process.Canvas.Solve.View {
	public class View_ : MonoBehaviour {
		[SerializeField] private Button requestButton;
		[SerializeField] private Button depotButton;
		[SerializeField] private Process.Canvas.Solve.View.Request.Request_ request;
		[SerializeField] private Process.Canvas.Solve.View.Depot.Depot_ depot;
		[SerializeField] private Process.Canvas.Solve.View.Vehicle.Vehicle_ vehicle;

		private void Awake() {
			requestButton.onClick.AddListener (() => {
				request.Show();
				depot.Hide();
				vehicle.Hide();
			});

			depotButton.onClick.AddListener (() => {
				request.Hide();
				depot.Show();
				vehicle.Hide();
			});

			Show ();
		}

		private void SetActive(bool active) {
			gameObject.SetActive (active);
		}

		public void Hide() {
			SetActive (false);
		}

		public void Show() {
			SetActive (true);
			request.Show ();
			depot.Hide ();
			vehicle.Hide ();
		}
	}
}