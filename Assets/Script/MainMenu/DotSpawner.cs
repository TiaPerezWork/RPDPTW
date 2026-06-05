using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MainMenu {
	public class DotSpawner : MonoBehaviour {
		[SerializeField] private Transform prefab;
		[SerializeField] private float maxTimer;

		private float timer;

		public void Update() {
			timer -= Time.deltaTime;

			if (timer <= 0) {
				timer = maxTimer;
				Instantiate (prefab);
			}
		}
	}
}