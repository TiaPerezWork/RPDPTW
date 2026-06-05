using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Manual.Canvas {
	public class Result : MonoBehaviour {
		[SerializeField] private UnityEngine.UI.Button button;
		[SerializeField] private InputField inputField;
		[SerializeField] private UnityEngine.UI.Text text;
		[SerializeField] private Image image;
		[SerializeField] private Canvas_ canvas;

		private void Awake() {
			button.onClick.AddListener (() => {
				canvas.Save();
				SceneManager.LoadScene("Manual");
			});

			Manager manager = Manager.Instance;
			manager.OnFinish += Manager_OnFinish;
			manager.OnIterate += Manager_OnIterate;
		}

		private void Manager_OnIterate(object sender, Manager.OnIterateEventArgs e) {
			text.text = e.index + "/" + e.count;
		}

		private void Manager_OnFinish(object sender, Manager.OnFinishEventArgs e) {
			text.gameObject.SetActive (false);
			image.gameObject.SetActive (false);
			inputField.text = e.log;
		}

		private void SetActive(bool active) {
			gameObject.SetActive (active);
		}

		public void Show() {
			SetActive(true);
		}

		public void Hide() {
			SetActive(false);
		}
	}
}