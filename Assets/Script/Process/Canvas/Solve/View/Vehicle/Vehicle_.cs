using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Canvas.Solve.View.Vehicle {
	public class Vehicle_ : MonoBehaviour {
		[SerializeField] private Text templateText;
		[SerializeField] private Transform layoutTransform;

		private List<Text> textList;
		private int index;

		private void Awake() {
			Hide ();
			templateText.Hide ();
			textList = new List<Text> ();
		}

		private void Start() {
			Process.Manager.Manager_ manager = Process.Manager.Manager_.Instance;
			manager.OnCreate += Manager_OnCreate;
			manager.OnFinish += Manager_OnFinish;
		}

		private void Manager_OnCreate(object sender, EventArgs e) {
			if (gameObject.activeSelf)
				Show(Process.Manager.Manager_.Instance.GetDepot (index), index);
		}

		private void Manager_OnFinish(object sender, EventArgs e) {
			if (gameObject.activeSelf)
				Show(Process.Manager.Manager_.Instance.GetDepot (index), index);
		}

		private void SetActive(bool active) {
			gameObject.SetActive (active);
		}

		public void Hide() {
			SetActive (false);
		}

		public void Show(Process.Manager.Solution.Depot depot, int index) {
			foreach (Text text in textList) text.Destroy ();

			textList.Clear ();
			SetActive (true);
			List<Process.Manager.Vehicle> vehicleList = depot.GetVehicleList ();

			for (int i = 0; i < vehicleList.Count; i++) {
				Text text = Instantiate (templateText, layoutTransform).GetComponent<Text> ();
				Manager.Vehicle vehicle = vehicleList [i];
				text.Show (i, vehicle, depot);
				textList.Add (text);
			}

			this.index = index;
		}
	}
}