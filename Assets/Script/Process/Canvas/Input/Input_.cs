using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MainMenu;
using Process.Canvas.Solve;
using Process.Canvas.Input;
using Process.Manager;

namespace Process.Canvas.Input {
	public class Input_ : MonoBehaviour {
		public static Input_ Instance;

		[SerializeField] private Button exitButton;
		[SerializeField] private Button startButton;
		[SerializeField] private Button vRP_Button;
		[SerializeField] private Option[] optionArray;
		[SerializeField] private Data data;
		[SerializeField] private Solve_ solve;
		[SerializeField] private Button rPDPTW_Button;

		private void Awake() {
			Instance = this;

			exitButton.onClick.AddListener (() => {
				Loader.Load("MainMenu");
			});

			startButton.onClick.AddListener (() => {
				bool[] boolArray = new bool[5];

				for (int i = 0; i < optionArray.Length; i++) 
					boolArray[i] = optionArray[i].Enabled();

				Manager_.Instance.StartProcess(boolArray);
				gameObject.SetActive (false);
				solve.Show();
				data.UpdateText();
			});

			vRP_Button.onClick.AddListener (() => {
				foreach (Option option in optionArray) 
					option.Disable();

				Fade(rPDPTW_Button);
			});

			for (int i = 0; i < optionArray.Length; i++) {
				Option option = optionArray [i];
				option.SetUp ();
			}

			rPDPTW_Button.onClick.AddListener (() => {
				foreach (Option option in optionArray) 
					option.Enable();

				LightUp(rPDPTW_Button);
			});
		}

		private void LightUp(Button button) {
			SetA (button, 255);
		}

		private void SetA(Button button, int a) {
			button.GetComponent<Image> ().color = new Color(0, 0, 0, (float)a/255);
		}

		private void Fade(Button button) {
			SetA (button, 150);
		}

		public void Fade() {
			Fade (rPDPTW_Button);
		}
	}
}