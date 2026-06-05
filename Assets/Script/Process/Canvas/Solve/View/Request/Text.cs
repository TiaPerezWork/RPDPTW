using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Process.Manager;
using Process.Canvas.Solve;

namespace Process.Canvas.Solve.View.Request {
	public class Text : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
		[SerializeField] private UnityEngine.UI.Text text;
		[SerializeField] private GameObject imageGameObject;
		[SerializeField] private Detail detail;

		private Process.Manager.Request request;

		private void SetActive(bool active) {
			gameObject.SetActive (active);
		}

		public void Hide() {
			SetActive(false);
		}

		public void Show(int i, Process.Manager.Request request) {
			SetActive (true);
			text.text = i.ToString();
			this.request = request;
		}

		public void OnPointerEnter(PointerEventData e) {
			imageGameObject.SetActive (true);
			text.color = Color.black;
			detail.ShowRequest (request);
			DepotManager.Instance.Fade ();
			RequestManager.Instance.HighLight (request);
			LineManager.Instance.Fade ();
		}

		public void OnPointerExit(PointerEventData e) {
			imageGameObject.SetActive (false);
			text.color = Color.white;
			detail.Hide ();
			DepotManager.Instance.Normal ();
			RequestManager.Instance.Normal ();
			LineManager.Instance.Normal();
		}
	}
}