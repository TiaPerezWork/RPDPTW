using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Process.Canvas.Input {
	[System.Serializable]
	public class Option {
		[SerializeField] private Button button;
		private bool enabled;

		private void SetA(int a) {
			button.GetComponent<Image> ().color = new Color (0, 0, 0, (float)a/255);
		}

		public void SetUp() {
			button.onClick.AddListener (() => {
				if (!enabled) Enable();
				else {
					Disable();
					Input_.Instance.Fade();
				}
			});
		}

		public void Disable() {
			enabled = false;
			SetA (150);
		}

		public void Enable() {
			enabled = true;
			SetA(255);
		}

		public bool Enabled() {
			return enabled;
		}
	}
}