using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Manual.Canvas {
	public class Canvas_ : MonoBehaviour {
		private static string Data;

		[SerializeField] private UnityEngine.UI.Button exitButton;
		[SerializeField] private UnityEngine.UI.Button startButton;
		[SerializeField] private InputField inputField;
		[SerializeField] private Result result;
		[SerializeField] private UnityEngine.UI.Button exampleButton;
		[SerializeField] private UnityEngine.UI.Button templateButton;
		[SerializeField] private Text text;

		private void Awake() {
			exitButton.onClick.AddListener (() => {
				MainMenu.Loader.Load("MainMenu");
			});

			startButton.onClick.AddListener (() => {
				result.Show();
				exampleButton.gameObject.SetActive(false);
				templateButton.gameObject.SetActive(false);

				try {
					Manager.Instance.Input(
						inputField.text.Split (
							new string[] {
								" ",
								"\n"
							},
							System.StringSplitOptions.None
						)
					);
				}
				catch {
					result.Hide();
					exampleButton.gameObject.SetActive(true);
					templateButton.gameObject.SetActive(true);
					text.Show();
				}
			});

			exampleButton.onClick.AddListener (() => {
				inputField.text = "3\n" +
					"10 20 30\n" +
					"2\n" +
					"0 0 1 2 3 0 10 10 20 2\n" +
					"1 4 5 6 7 20 30 30 40 3\n" +
					"2\n" +
					"8 9 2\n" +
					"0 1\n" +
					"10 11 1\n" +
					"2\n" +
					"5";
			});

			if (Data != string.Empty) {
				inputField.text = Data;
				Data = "";
			}
		}

		public void Show() {
			exampleButton.gameObject.SetActive(true);
			templateButton.gameObject.SetActive(true);
		}

		public void Save() {
			Data = inputField.text;
		}
	}
}