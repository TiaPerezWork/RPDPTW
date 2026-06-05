using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MainMenu;

namespace InputStructure {
	public class InputStructure_Canvas: MonoBehaviour {
		[SerializeField] private Button exitButton;
		[SerializeField] private Button vRP_Button;
		[SerializeField] private Button vRPTW_Button;
		[SerializeField] private Button cVRP_Button;
		[SerializeField] private Button mDVRP_Button;
		[SerializeField] private Button sDVRP_Button;
		[SerializeField] private Button oVRP_Button;
		[SerializeField] private Button rPDVRPTW_Button;
		[SerializeField] private Text solutionText;
		[SerializeField] private Text requestText;
		[SerializeField] private Text vehicleTypeText;
		[SerializeField] private Text depotText;
		[SerializeField] private Text vehicleText;
		[SerializeField] private Text routeText;

		private Image image;
		private Text text;

		public void Awake() {
			exitButton.onClick.AddListener (() => {
				Loader.Load("MainMenu");
			});

			vRP_Button.onClick.AddListener (() => {
				ChangeColor(vRP_Button);

				solutionText.text = "Solution {\n" +
					"\tUnassignedRequestList\n" +
					"\tAssignedRequestList\n" +
					"\tDepotList (1)\n" +
					"\tCost\n" +
					"}";

				requestText.text = "Request {\n" +
					"\tPickUpLocation\n" +
					"\tDeliverLocation\n" +
					"}";

				Clear(vehicleTypeText);

				depotText.text = "Depot {\n" +
					"\tLocation\n" +
					"\tVehicleList\n" +
					"}";

				vehicleText.text = "Vehicle {\n" +
					"\tRoute\n" +
					"}";

				routeText.text = "Route {\n" +
					"\tLocationList\n" +
					"}";
			});

			vRPTW_Button.onClick.AddListener(() => {
				ChangeColor(vRPTW_Button);

				solutionText.text = "Solution {\n" +
					"\tUnassignedRequestList\n" +
					"\tAssignedRequestList\n" +
					"\tDepotList (1)\n" +
					"\tCost\n" +
					"}";

				requestText.text = "Request {\n" +
					"\tPickUpLocation\n" +
					"\tDeliverLocation\n" +
					"\tPickUpTimeWindow\n" +
					"\tDeliverTimeWindow\n" +
					"\tServiceTime\n" +
					"}";

				Clear(vehicleTypeText);

				depotText.text = "Depot {\n" +
					"\tLocation\n" +
					"\tVehicleList\n" +
					"}";

				vehicleText.text = "Vehicle {\n" +
					"\tRoute\n" +
					"}";

				routeText.text = "Route {\n" +
					"\tLocationList\n" +
					"}";
			});

			cVRP_Button.onClick.AddListener(() => {
				ChangeColor(cVRP_Button);

				solutionText.text = "Solution {\n" +
					"\tUnassignedRequestList\n" +
					"\tAssignedRequestList\n" +
					"\tDepotList (1)\n" +
					"\tCost\n" +
					"}";

				requestText.text = "Request {\n" +
					"\tPickUpLocation\n" +
					"\tDeliverLocation\n" +
					"\tLoad\n" +
					"}";

				vehicleTypeText.text = "VehicleType {\n" +
					"\tName\n" +
					"\tCapacity\n" +
					"}";

				depotText.text = "Depot {\n" +
					"\tLocation\n" +
					"\tVehicleList\n" +
					"}";

				vehicleText.text = "Vehicle {\n" +
					"\tRoute\n" +
					"\tVehicleType\n" +
					"}";

				routeText.text = "Route {\n" +
					"\tLocationList\n" +
					"}";
			});

			mDVRP_Button.onClick.AddListener(() => {
				ChangeColor(mDVRP_Button);

				solutionText.text = "Solution {\n" +
					"\tUnassignedRequestList\n" +
					"\tAssignedRequestList\n" +
					"\tDepotList (n)\n" +
					"\tCost\n" +
					"}";

				requestText.text = "Request {\n" +
					"\tPickUpLocation\n" +
					"\tDeliverLocation\n" +
					"}";

				Clear(vehicleTypeText);

				depotText.text = "Depot {\n" +
					"\tLocation\n" +
					"\tVehicleList\n" +
					"}";

				vehicleText.text = "Vehicle {\n" +
					"\tRoute\n" +
					"}";

				routeText.text = "Route {\n" +
					"\tLocationList\n" +
					"}";
			});

			sDVRP_Button.onClick.AddListener(() => {
				ChangeColor(sDVRP_Button);

				solutionText.text = "Solution {\n" +
					"\tUnassignedRequestList\n" +
					"\tAssignedRequestList\n" +
					"\tDepotList (1)\n" +
					"\tCost\n" +
					"}";

				requestText.text = "Request {\n" +
					"\tPickUpLocation\n" +
					"\tDeliverLocation\n" +
					"\tVehicleType\n" +
					"}";

				vehicleTypeText.text = "VehicleType {\n" +
					"\tName\n" +
					"\tCapacity\n" +
					"}";

				depotText.text = "Depot {\n" +
					"\tLocation\n" +
					"\tVehicleList\n" +
					"}";

				vehicleText.text = "Vehicle {\n" +
					"\tRoute\n" +
					"}";

				routeText.text = "Route {\n" +
					"\tLocationList\n" +
					"}";
			});

			oVRP_Button.onClick.AddListener(() => {
				ChangeColor(oVRP_Button);

				solutionText.text = "Solution {\n" +
					"\tUnassignedRequestList\n" +
					"\tAssignedRequestList\n" +
					"\tDepotList (1)\n" +
					"\tCost\n" +
					"}";

				requestText.text = "Request {\n" +
					"\tPickUpLocation\n" +
					"\tDeliverLocation\n" +
					"}";

				Clear(vehicleTypeText);

				depotText.text = "Depot {\n" +
					"\tLocation\n" +
					"\tVehicleList\n" +
					"}";

				vehicleText.text = "Vehicle {\n" +
					"\tRoute\n" +
					"}";

				routeText.text = "Route {\n" +
					"\tLocationList\n" +
					"\t(ends at last delivery location)\n" +
					"}";
			});

			rPDVRPTW_Button.onClick.AddListener(() => {
				ChangeColor(rPDVRPTW_Button);

				solutionText.text = "Solution {\n" +
					"\tUnassignedRequestList\n" +
					"\tAssignedRequestList\n" +
					"\tDepotList (n)\n" +
					"\tCost\n" +
					"}";

				requestText.text = "Request {\n" +
					"\tPickUpLocation\n" +
					"\tDeliverLocation\n" +
					"\tPickUpTimeWindow\n" +
					"\tDeliverTimeWindow\n" +
					"\tLoad\n" +
					"\tServiceTime\n" +
					"\tVehicleType\n" +
					"}";

				vehicleTypeText.text = "VehicleType {\n" +
					"\tName\n" +
					"\tCapacity\n" +
					"}";

				depotText.text = "Depot {\n" +
					"\tLocation\n" +
					"\tVehicleList\n" +
					"}";

				vehicleText.text = "Vehicle {\n" +
					"\tRoute\n" +
					"\tVehicleType\n" +
					"}";

				routeText.text = "Route {\n" +
					"\tLocationList\n" +
					"\t(might end at last delivery location)\n" +
					"}";
			});

			Clear (solutionText);
			Clear (requestText);
			Clear (vehicleTypeText);
			Clear (depotText);
			Clear (vehicleText);
			Clear (routeText);
		}

		public void Update() {
			if (Input.GetKeyDown (KeyCode.Space)) {
				ChangeColor(vRP_Button);

				solutionText.text = "Solution {\n" +
					"\tUnassignedRequestList\n" +
					"\tAssignedRequestList\n" +
					"\tDepotList (1)\n" +
					"\tCost\n" +
					"}";

				requestText.text = "Request {\n" +
					"\tPickUpLocation\n" +
					"\tDeliverLocation\n" +
					"}";

				Clear(vehicleTypeText);

				depotText.text = "Depot {\n" +
					"\tLocation\n" +
					"\tVehicleList\n" +
					"}";

				vehicleText.text = "Vehicle {\n" +
					"\tRoute\n" +
					"}";

				routeText.text = "Route {\n" +
					"\tLocationList\n" +
					"}";
			}
		}

		private void Clear(Text text) {
			text.text = "";
		}

		private void ChangeColor(Button button) {
			if (image != null) {
				image.color = Color.black;
				text.color = Color.white;
			}

			image = button.GetComponent<Image> ();
			image.color = Color.white;
			text = button.GetComponentInChildren<Text> ();
			text.color = Color.black;
		}
	}
}