using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Graph.Canvas {
	public class Graph1 : MonoBehaviour {
		[SerializeField] private Transform bottomTextTransform;
		[SerializeField] private Transform containerTransform;
		[SerializeField] private Transform blackTemplateImage;
		[SerializeField] private Transform pinkTemplateImage;
		[SerializeField] private Transform leftTextTransform;

		private List<RectTransform> blackRectTransformList;
		private List<float> currentCostList;
		private float minCost;
		private float maxCost;
		private List<RectTransform> pinkRectTransformList;
		private List<int> indexList;
		private List<float> bestCostList;
		private List<Transform> leftTextTransformList;
		private float minPad;
		private float maxPad;

		private void Start() {
			Manager manager = Manager.Instance;
			manager.OnIterate += Manager_OnIterate;
			int count = GetCount () / 100;
			float distance = 760f / count;
			int value = 100;

			for (int i = 1; i <= count; i++) {
				Transform instantiatedBottomTextTransform = Instantiate (bottomTextTransform, transform).transform;
				instantiatedBottomTextTransform.GetComponent<RectTransform> ().anchoredPosition = new Vector2 (20 + i*distance, 20);
				instantiatedBottomTextTransform.GetComponent<Text> ().text = (value*i).ToString();
			}

			blackRectTransformList = new List<RectTransform> ();
			currentCostList = new List<float> ();
			pinkRectTransformList= new List<RectTransform> ();
			indexList = new List<int> ();
			bestCostList = new List<float> ();
			leftTextTransformList = new List<Transform> ();
			UpdateText ();
		}

		private void UpdateText() {
			foreach (Transform instantiatedLeftTextTransform in leftTextTransformList) 
				Destroy (instantiatedLeftTextTransform.gameObject);

			leftTextTransformList.Clear ();
			float cost = minCost;

			while (cost < maxCost) {
				Transform instantiatedLeftTextTransform = Instantiate (leftTextTransform, transform);
				instantiatedLeftTextTransform.GetComponent<Text> ().text = cost.ToString();

				instantiatedLeftTextTransform.GetComponent<RectTransform> ().anchoredPosition = new Vector2 (
					15f,
					(cost-minCost) / GetHeight()*GetRect().height + 20f
				);

				leftTextTransformList.Add (instantiatedLeftTextTransform);
				cost += 100f;
				instantiatedLeftTextTransform.gameObject.SetActive (true);
			}
		}

		private int GetCount() {
			return Manager.Instance.GetCount ();
		}

		private void Manager_OnIterate(object sender, Manager.OnIterateEventArgs e) {
			Transform imageTransform = Instantiate (blackTemplateImage, containerTransform);
			imageTransform.gameObject.SetActive (true);
			RectTransform rectTransform = imageTransform.GetComponent<RectTransform> ();
			Rect rect = GetRect();
			float currentCost = e.currentCost;
			float pad = 100f;

			if (minCost == 0) {
				minCost = Mathf.FloorToInt((currentCost - pad)/100f) * 100f;
				minPad = currentCost - minCost;
				maxCost = Mathf.CeilToInt ((currentCost + pad) / 100f) * 100f;
				maxPad = maxCost - currentCost;
				UpdateText ();
			} else {
				if (minCost > currentCost - minPad) {
					minCost = Mathf.FloorToInt((currentCost - pad)/100f) * 100f;
					minPad = currentCost - minCost;
					UpdateRectTransform ();
					UpdateText ();
				} else if (maxCost < currentCost + maxPad) {
					maxCost = Mathf.CeilToInt ((currentCost + pad)/100f) * 100f;
					maxPad = maxCost - currentCost;
					UpdateRectTransform ();
					UpdateText ();
				}
			}

			rectTransform.anchoredPosition = new Vector2 (
				(e.index - 1) * (rect.width/GetCount()), 
				0f
			);

			rectTransform.sizeDelta = new Vector2 (2, (e.currentCost - minCost)/GetHeight()*rect.height);
			blackRectTransformList.Add (rectTransform);
			currentCostList.Add (e.currentCost);

			if (e.bestCost == e.currentCost) {
				imageTransform = Instantiate (pinkTemplateImage, containerTransform);
				imageTransform.gameObject.SetActive (true);
				rectTransform = imageTransform.GetComponent<RectTransform> ();

				rectTransform.anchoredPosition = new Vector2 (
					0f,
					(e.bestCost - minCost)/GetHeight()*rect.height
				);

				rectTransform.sizeDelta = new Vector2 (e.index * (rect.width/GetCount()), 2);
				pinkRectTransformList.Add (rectTransform);
				indexList.Add (e.index);
				bestCostList.Add (e.bestCost);
			}
		}

		private float GetHeight() {
			return maxCost - minCost;
		}

		private Rect GetRect() {
			return containerTransform.GetComponent<RectTransform>().rect;
		}

		private void UpdateRectTransform() {
			Rect rect = GetRect ();

			for (int i = 0; i < blackRectTransformList.Count; i++) {
				RectTransform rectTransform = blackRectTransformList [i];

				rectTransform.anchoredPosition = new Vector2 (
					i * (rect.width/GetCount()), 
					0f
				);

				rectTransform.sizeDelta = new Vector2 (2, (currentCostList[i] - minCost)/GetHeight()*rect.height);
			}

			for (int i = 0; i < indexList.Count; i++) {
				RectTransform rectTransform = pinkRectTransformList [i];

				rectTransform.anchoredPosition = new Vector2 (
					0f,
					(bestCostList[i] - minCost)/GetHeight()*rect.height
				);

				rectTransform.sizeDelta = new Vector2 (indexList[i] * (rect.width/GetCount()), 2);
			}
		}
	}
}