using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Process.Manager;
using Process.Canvas.Solve.View;

namespace Process.Canvas.Solve {
	public class Layout : MonoBehaviour {
		[SerializeField] private Button pauseButton;
		[SerializeField] private Button reduceButton;
		[SerializeField] private Button addButton;
		[SerializeField] private Button nextButton;
		[SerializeField] private Text text;
		[SerializeField] private View_ view;

		private void Start() {
			Manager_ manager = Manager_.Instance;

			pauseButton.onClick.AddListener (() => {
				if (!manager.Paused()) {
					manager.Pause();
					SetText("RESUME");
					view.Show();
				}
				else {
					manager.Resume();
					SetText("PAUSE");
					view.Hide();
				}
			});

			reduceButton.onClick.AddListener (() => {
				manager.Reduce();
				UpdateText();
			});

			addButton.onClick.AddListener (() => {
				manager.Add();
				UpdateText();
			});

			nextButton.onClick.AddListener (() => {
				manager.Next();
			});
		}

		private void UpdateText() {
			text.text = "x" + Manager_.Instance.GetSpeed();
		}

		private void SetText(string text) {
			pauseButton.GetComponentInChildren<Text>().text = text;
		}
	}
}