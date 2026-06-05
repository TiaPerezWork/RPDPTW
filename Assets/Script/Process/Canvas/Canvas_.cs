using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Canvas {
	public class Canvas_ : MonoBehaviour {
		[SerializeField] private GameObject inputGameObject;
		[SerializeField] private GameObject solveGameObject;

		public void Awake () {
			inputGameObject.SetActive (true);
			solveGameObject.SetActive (false);
		}
	}
}