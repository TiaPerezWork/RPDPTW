using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process {
	public class Line : MonoBehaviour {
		[SerializeField] private Transform lineTransform;
		[SerializeField] private List<SpriteRenderer> spriteRendererList;

		private List<Location> locationList;

		private void Awake() {
			locationList = new List<Location> ();
		}

		private void SetOrder(int order) {
			foreach (SpriteRenderer spriteRenderer in spriteRendererList) 
				spriteRenderer.sortingOrder = order;
		}

		private void SetColor(Color color) {
			foreach (SpriteRenderer spriteRenderer in spriteRendererList) 
				spriteRenderer.color = color;
		}

		public void SetUp(List<Location> locationList, int i) {
			Location location0 = locationList [i];
			Vector2 position0 = location0.GetPosition ();
			Location location1 = locationList [i + 1];
			Vector2 position1 = location1.GetPosition ();
			transform.position = (position0 + position1)/2;
			transform.right = (position1 - position0).normalized;
			Vector3 scale = lineTransform.localScale;
			scale.x = (Vector2.Distance (position0, position1));
			lineTransform.localScale = scale;
			this.locationList.Add (location0);
			this.locationList.Add (location1);
		}

		public void SetUpGreen(List<Location> locationList, int i) {
			SetUp (locationList, i);
			SetColor (Color.green);
			SetOrder (2);
		}

		public void Destroy() {
			GameObject.Destroy (gameObject);
		}

		public List<Location> GetLocationList() {
			return locationList;
		}

		public void TurnRed() {
			SetColor (Color.red);
			SetOrder (1);
		}

		public void Fade() {
			foreach (SpriteRenderer spriteRenderer in spriteRendererList) {
				Color color = spriteRenderer.color;
				color.a = (float)10 / 255;
				spriteRenderer.color = color;
			}
		}

		public void Normal() {
			foreach (SpriteRenderer spriteRenderer in spriteRendererList) {
				Color color = spriteRenderer.color;
				color.a = 1;
				spriteRenderer.color = color;
			}
		}
	}
}