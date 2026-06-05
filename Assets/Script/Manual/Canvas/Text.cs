using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Manual.Canvas {
	public class Text : MonoBehaviour {
		[SerializeField] private float maxTimer;

		private float timer;

		private void Update() {
			timer -= Time.deltaTime;

			if (timer <= 0f) 
				gameObject.SetActive (false);	
		}

		public void Show() {
			gameObject.SetActive (true);
			timer = maxTimer;
		}
	}
}