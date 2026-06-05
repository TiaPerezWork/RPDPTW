using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MainMenu {
	public class Layout : MonoBehaviour {
		[SerializeField] private Button inputStructureButton;
		[SerializeField] private Button processButton;
		[SerializeField] private Button quitButton;
		[SerializeField] private Button graphButton;
		[SerializeField] private Button manualButton;

		public void Awake() {
			inputStructureButton.onClick.AddListener (() => {
				Loader.Load("InputStructure");
			});

			processButton.onClick.AddListener (() => {
				Loader.Load("Process");
			});

			graphButton.onClick.AddListener (() => {
				Loader.Load("Graph");
			});

			quitButton.onClick.AddListener (() => {
				Application.Quit();
			});

			manualButton.onClick.AddListener (() => {
				Loader.Load("Manual");
			});
		}
	}
}