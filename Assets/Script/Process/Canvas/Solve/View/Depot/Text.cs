using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Process.Canvas.Solve.View.Depot {
	public class Text : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler {
		[SerializeField] private UnityEngine.UI.Text text;
		[SerializeField] private GameObject imageGameObject;
		[SerializeField] private Process.Canvas.Solve.View.Vehicle.Vehicle_ vehicle;
		[SerializeField] private Depot_ depot_;
		[SerializeField] private Detail detail;

		private Manager.Solution.Depot depot;
		private int index;

		private void SetActive(bool active) {
			gameObject.SetActive (active);
		}

		private void Fade() {
			imageGameObject.SetActive (false);
			text.color = Color.white;
			DepotManager.Instance.Normal();
			RequestManager.Instance.Normal();
			LineManager.Instance.Normal();
			detail.Hide ();
		}

		public void Hide() {
			SetActive(false);
		}

		public void Show(int i, Manager.Solution.Depot depot) {
			SetActive (true);
			text.text = i.ToString();
			this.depot = depot;
			this.index = i;
		}

		public void OnPointerEnter(PointerEventData e) {
			imageGameObject.SetActive (true);
			text.color = Color.black;
			DepotManager.Instance.HighLight (depot);
			RequestManager.Instance.Fade ();

			foreach (Manager.Vehicle vehicle in depot.GetVehicleList ()) 
				vehicle.HighLight ();

			LineManager.Instance.HighLight (depot);
			detail.ShowDepot (depot);
		}

		public void OnPointerExit(PointerEventData e) {
			Fade ();
		}

		public void OnPointerClick(PointerEventData e) {
			vehicle.Show (depot, index);
			depot_.Hide ();
			Fade ();
		}

		public void Destroy() {
			Destroy (gameObject);
		}
	}
}