using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Process.Manager;

namespace Process {
	public class Location : MonoBehaviour {
		[SerializeField] private SpriteRenderer spriteRenderer;

		private Request request;
		private LocationType locationType;
		private bool isLocation;
		private Color color;
		private bool highLighting = false;

		private void Awake() {
			Manager_.Instance.OnUpdate += Manager_OnUpdate;
			if (transform.GetComponent<Depot>() == null) isLocation = true;
		}

		private void Manager_OnUpdate(object sender, EventArgs e) {
			if (isLocation) SetColor (Color.black);
		}

		private void SetColor(Color color) {
			spriteRenderer.color = color;
		}

		private float GetRandom(float max) {
			return UnityEngine.Random.Range (-max, max);
		}

		private void HighLight(Color color) {
			if (spriteRenderer == null)
				return;

			this.color = spriteRenderer.color;
			this.color.a = 1;
			spriteRenderer.color = color;
			highLighting = true;
		}

		private void Show() {
			gameObject.SetActive (true);
		}

		public float GetDistance(Location location) {
			return Vector3.Distance (transform.position, location.transform.position);
		}

		public void SetPickUpRequest(Request request) {
			this.request = request;
			locationType = LocationType.PickUp;
		}

		public void SetDeliverRequest(Request request) {
			this.request = request;
			locationType = LocationType.Deliver;
		}

		public Request GetRequest() {
			return request;
		}

		public LocationType GetLocationType() {
			return locationType;
		}

		public bool CompareRequest(Request request) {
			return request == this.request;
		}

		public string GetString() {
			Vector2 position = GetPosition ();
			return "(" + position.x + ", " + position.y + ")";
		}

		public Vector2 GetPosition() {
			return (Vector2)transform.position;
		}

		public void Destroy() {
			Destroy (gameObject);
		}

		public void Random(float max) {
			Show ();
			transform.position = new Vector2 (GetRandom (max), GetRandom (max));
		}

		public void TurnRed() {
			SetColor (Color.red);
		}

		public void TurnGreen() {
			SetColor (Color.green);
		}

		public void Fade() {
			Color color = spriteRenderer.color;
			color.a = (float)10 / 255;
			spriteRenderer.color = color;
		}

		public void Normal() {
			if (!highLighting) {
				Color color = spriteRenderer.color;
				color.a = 1;
				spriteRenderer.color = color;
			} else {
				spriteRenderer.color = color;
				highLighting = false;
			}
		}

		public void HighLight() {
			HighLight (Color.black);
		}

		public void HighLightPickUp() {
			HighLight (Color.blue);
		}

		public void HighLightDeliver() {
			HighLight (Color.red);
		}
	}
}