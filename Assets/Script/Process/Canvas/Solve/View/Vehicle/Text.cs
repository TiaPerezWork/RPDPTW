using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Process.Manager;

namespace Process.Canvas.Solve.View.Vehicle {
	public class Text : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler  {
		[SerializeField] private UnityEngine.UI.Text text;
		[SerializeField] private GameObject imageGameObject;
		[SerializeField] private Detail detail;

		private Manager.Vehicle vehicle;
		private Process.Manager.Solution.Depot depot;

		private void SetActive(bool active) {
			gameObject.SetActive (active);
		}

		public void Hide() {
			SetActive(false);
		}

		public void Show(int i, Manager.Vehicle vehicle, Process.Manager.Solution.Depot depot) {
			SetActive (true);
			text.text = i.ToString();
			this.vehicle = vehicle;
			this.depot = depot;
		}

		public void OnPointerEnter(PointerEventData e) {
			imageGameObject.SetActive (true);
			text.color = Color.black;
			detail.ShowVehicle (vehicle);
			DepotManager.Instance.HighLight (depot);
			RequestManager.Instance.Fade();
			vehicle.HighLight ();
			LineManager.Instance.HighLight (vehicle);
		}

		public void OnPointerExit(PointerEventData e) {
			imageGameObject.SetActive (false);
			text.color = Color.white;
			detail.Hide ();
			DepotManager.Instance.Normal ();
			RequestManager.Instance.Normal ();
			LineManager.Instance.Normal ();
		}

		public void Destroy() {
			Destroy (gameObject);
		}
	}
}