using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Process.Canvas.Solve {	
	public class Step : MonoBehaviour {
		[SerializeField] private GameObject randomGameObject;
		[SerializeField] private GameObject worstGameObject;
		[SerializeField] private GameObject greedyGameObject;
		[SerializeField] private GameObject regretGameObject;
		[SerializeField] private GameObject updateGameObject;
		[SerializeField] private GameObject createGameObject;
		[SerializeField] private Text randomText;
		[SerializeField] private Text worstText;
		[SerializeField] private Text greedyText;
		[SerializeField] private Text regretText;
		[SerializeField] private GameObject relatedGameObject;
		[SerializeField] private Text relatedText;

		private void Start() {
			Process.Manager.Manager_ manager = Process.Manager.Manager_.Instance;
			manager.OnCreate += Manager_OnCreate;
			manager.OnRandom += Manager_OnRandom;
			manager.OnWorst += Manager_OnWorst;
			manager.OnGreedy += Manager_OnGreedy;
			manager.OnRegret += Manager_OnRegret;
			manager.OnUpdate += Manager_OnUpdate;
			manager.OnImprove += Manager_OnImprove;
			manager.OnRelated += Manager_OnRelated;
		}

		private void Manager_OnCreate(object sender, EventArgs e) {
			On (createGameObject);
			Off (worstGameObject);
			Off (randomGameObject);
			Off (greedyGameObject);
			Off (regretGameObject);
			Off (updateGameObject);
			Off (relatedGameObject);
		}

		private void Manager_OnRandom(object sender, EventArgs e) {
			Off (createGameObject);
			On (randomGameObject);
			Off (worstGameObject);
			Off (greedyGameObject);
			Off (regretGameObject);
			Off (updateGameObject);
			Off (relatedGameObject);
		}

		private void On(GameObject onGameObject) {
			SetColor (onGameObject, Color.white, Color.black);
		}

		private void SetColor(GameObject setGameObject, Color imageColor, Color textColor) {
			setGameObject.GetComponentInChildren<Image> ().color = imageColor;
			setGameObject.GetComponentInChildren<Text> ().color = textColor;
		}

		private void Off(GameObject offGameObject) {
			SetColor (offGameObject, Color.black, Color.white);
		}

		private void Manager_OnWorst(object sender, EventArgs e) {
			Off (createGameObject);
			Off (randomGameObject);
			On (worstGameObject);
			Off (greedyGameObject);
			Off (regretGameObject);
			Off (updateGameObject);
			Off (relatedGameObject);
		}

		private void Manager_OnGreedy(object sender, EventArgs e) {
			Off (createGameObject);
			Off (randomGameObject);
			Off (worstGameObject);
			On (greedyGameObject);
			Off (regretGameObject);
			Off (updateGameObject);
			Off (relatedGameObject);
		}

		private void Manager_OnRegret(object sender, EventArgs e) {
			Off (createGameObject);
			Off (randomGameObject);
			Off (worstGameObject);
			Off (greedyGameObject);
			On (regretGameObject);
			Off (updateGameObject);
			Off (relatedGameObject);
		}

		private void Manager_OnUpdate(object sender, EventArgs e) {
			Off (createGameObject);
			Off (randomGameObject);
			Off (worstGameObject);
			Off (greedyGameObject);
			Off (regretGameObject);
			On (updateGameObject);
			Off (relatedGameObject);
		}

		private void Manager_OnImprove(object sender, Process.Manager.Manager_.OnImproveEventArgs e) {
			int index = e.destroyIndex;
			int[] weightArray = e.destroyWeightArray;

			switch (index) {
			case 0:
				randomText.text = "Random - " + weightArray [index];
				break;
			case 1:
				worstText.text = "Worst - " + weightArray [index];
				break;
			case 2:
				relatedText.text = "Related - " + weightArray [index];
				break;
			}

			index = e.repairIndex;
			weightArray = e.repairWeightArray;

			switch (index) {
			case 0:
				greedyText.text = "Greedy - " + weightArray [index];
				break;
			case 1:
				regretText.text = "Regret - " + weightArray [index];
				break;
			}
		}

		private void Manager_OnRelated(object sender, EventArgs e) {
			Off (createGameObject);
			Off (randomGameObject);
			Off (worstGameObject);
			Off (greedyGameObject);
			Off (regretGameObject);
			Off (updateGameObject);
			On (relatedGameObject);
		}
	}
}