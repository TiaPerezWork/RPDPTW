using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Process.Manager;

namespace Process.Canvas.Solve.View.Request {
	public class Request_ : MonoBehaviour {
		[SerializeField] private Text templateText;
		[SerializeField] private Transform layoutTransform;

		private void Awake() {
			templateText.Hide ();
		}

		private void Start() {
			List<Manager.Request> requestList = RequestManager.Instance.GetRequestList ();

			for (int i = 0; i < requestList.Count; i++) {
				Manager.Request request = requestList [i];
				Text text = Instantiate (templateText, layoutTransform).GetComponent<Text> ();
				text.Show (i, request);
			}
		}

		private void SetActive(bool active) {
			gameObject.SetActive (active);
		}

		public void Show() {
			SetActive (true);
		}

		public void Hide() {
			SetActive (false);
		}
	}
}