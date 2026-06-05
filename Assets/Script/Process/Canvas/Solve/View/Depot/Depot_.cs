using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Canvas.Solve.View.Depot {
	public class Depot_ : MonoBehaviour {
		[SerializeField] private Text templateText;
		[SerializeField] private Transform layoutTransform;

		private List<Text> textList;

		private void Awake() {
			templateText.Hide ();
		}

		private void Start() {
			Process.Manager.Manager_ manager = Process.Manager.Manager_.Instance;
			manager.OnCreate += Manager_OnCreate;
			manager.OnFinish += Manager_OnFinish;
		}

		private void Manager_OnFinish(object sender, EventArgs e) {
			UpdateText ();
		}

		private void Manager_OnCreate(object sender, EventArgs e) {
			UpdateText ();
		}

		private void SetActive(bool active) {
			gameObject.SetActive (active);
		}

		private void UpdateText() {
			foreach (Text text in textList)
				text.Destroy ();	

			textList.Clear ();

			List<Manager.Solution.Depot> depotList = Process.Manager.Manager_.Instance.GetDepotList();

			for (int i = 0; i < depotList.Count; i++) {
				Manager.Solution.Depot depot = depotList[i];
				Text text = Instantiate (templateText, layoutTransform).GetComponent<Text> ();
				text.Show (i, depot);
				textList.Add (text);
			}
		}

		public void Hide() {
			SetActive (false);
		}

		public void Show() {
			if (textList == null)
				textList = new List<Text> ();
			
			SetActive (true);
			UpdateText ();
		}
	}
}