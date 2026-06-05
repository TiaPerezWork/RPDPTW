using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Process.Canvas.Solve.View;

namespace Process.Canvas.Solve {
	public class Solve_ : MonoBehaviour {
		public static Solve_ Instance;

		[SerializeField] private Button button;
		[SerializeField] private View_ view;

		public void Awake() {
			Instance = this;

			button.onClick.AddListener (() => {
				SceneManager.LoadScene(SceneManager.GetActiveScene().name);
			});

			view.Hide ();
		}

		public void Show() {
			gameObject.SetActive (true);
		}
	}
}