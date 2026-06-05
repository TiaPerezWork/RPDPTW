using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MainMenu {
	public class Dot : MonoBehaviour {
		[SerializeField] private int width;
		[SerializeField] private int height;
		[SerializeField] private float destroyTimer = 2f;

		public void Awake() {
			transform.position = new Vector3 (Random.Range(-width, width), Random.Range(-height, height));
		}

		public void Update() {
			destroyTimer -= Time.deltaTime;

			if (destroyTimer <= 0f) Destroy (gameObject);
		}
	}
}