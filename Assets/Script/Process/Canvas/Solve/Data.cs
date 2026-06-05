using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Process.Manager;

namespace Process.Canvas.Solve {
	public class Data : MonoBehaviour {
		[SerializeField] private Text text;

		private void Start() {
			Manager_.Instance.OnUpdate += Manager_OnUpdate;
		}

		private void Manager_OnUpdate(object sender, EventArgs e) {
			UpdateText ();
		}

		public void UpdateText() {
			int count = 0;
			int maxCount = 0;
			float temperature = 0f;
			float currentCost = 0f;
			float bestCost = 0f;
			Manager_.Instance.GetData (out count, out maxCount, out temperature, out currentCost, out bestCost);

			text.text = "Iteration: " + count + "/" + maxCount + "\n" +
				"Temperature: " + temperature + "\n" +
				"Current cost: " + currentCost + "\n" +
				"Best cost: " + bestCost;
		}
	}
}