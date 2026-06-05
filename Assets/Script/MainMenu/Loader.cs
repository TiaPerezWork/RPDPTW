using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MainMenu {
	public class Loader : MonoBehaviour {
		public static string SceneName;

		public static void Load(string sceneName) {
			SceneName = sceneName;
			SceneManager.LoadScene ("Loading");
		}
	}
}