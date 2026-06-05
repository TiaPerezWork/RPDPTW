using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Canvas {
	public class Canvas_ : MonoBehaviour {
		[SerializeField] private Button newButton;
		[SerializeField] private Button exitButton;

		private void Awake() {
			newButton.onClick.AddListener (() => {
				SceneManager.LoadScene("Graph");
			});

			exitButton.onClick.AddListener (() => {
				MainMenu.Loader.Load("MainMenu");
			});
		}
	}
}