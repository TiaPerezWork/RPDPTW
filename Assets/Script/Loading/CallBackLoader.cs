using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using MainMenu;

namespace Loading {
	public class CallBackLoader : MonoBehaviour {
		private bool updated = false;

		public void Update() {
			if (!updated) {
				updated = true;
				return;
			}

			SceneManager.LoadScene (Loader.SceneName);
		}
	}
}