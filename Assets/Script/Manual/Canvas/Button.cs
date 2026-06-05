using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Manual.Canvas {
	public class Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
		[SerializeField] private GameObject templateGameObject;

		public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData e) {
			templateGameObject.SetActive (true);
		}

		public void OnPointerExit(UnityEngine.EventSystems.PointerEventData e) {
			templateGameObject.SetActive (false);
		}
	}
}