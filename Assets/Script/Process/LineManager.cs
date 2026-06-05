using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process {
	public class LineManager : MonoBehaviour {
		public static LineManager Instance;

		[SerializeField] private GameObject linePrefab;

		private List<Line> processLineList;
		private List<Line> highLightLineList;

		private void Awake() {
			Instance = this;
			processLineList = new List<Line> ();
			highLightLineList = new List<Line> ();
		}

		private void Start() {
			Process.Manager.Manager_ manager = Process.Manager.Manager_.Instance;
			manager.OnCreate += Manager_OnCreate;
			manager.OnUpdate += Manager_OnUpdate;
			manager.OnFinish += Manager_OnFinish;
		}

		public void TurnRed(Process.Manager.Request request) {
			TurnRed (request.GetPickupLocation ());
			TurnRed (request.GetDeliverLocation ());
		}

		private void Manager_OnFinish(object sender, EventArgs e) {
			Draw (Process.Manager.Manager_.Instance.GetBestRouteList());
		}

		private void TurnRed(Location location) {
			int count = processLineList.Count;

			for (int i = 0; i < count; i++) {
				Line line = processLineList [i];

				foreach (Location lineLocation in line.GetLocationList ()) {
					if (lineLocation == location) {
						line.TurnRed ();

						if (i < count - 1) {
							line = processLineList [i + 1];

							foreach (Location checkLineLocation in line.GetLocationList ()) 
								if (lineLocation == location) {
									line.TurnRed ();
									return;
								}
						}

						return;
					}
				}
			}
		}

		private void Manager_OnUpdate(object sender, EventArgs e) {
			Draw (Process.Manager.Manager_.Instance.GetTemporaryRouteList());
		}

		private void Draw(List<Process.Manager.Route> routeList) {
			foreach (Line line in processLineList) line.Destroy ();

			processLineList.Clear ();

			foreach (Process.Manager.Route route in routeList) {
				List<Location> locationList = route.GetLocationList ();

				for (int i = 0; i < locationList.Count - 1; i++) {
					Line line = GetProcessLine();
					line.SetUp (locationList, i);
				}
			}
		}

		private void Manager_OnCreate(object sender, EventArgs e) {
			Draw (Process.Manager.Manager_.Instance.GetTemporaryRouteList());
		}

		public void Insert(List<Process.Manager.DrawData> drawDataList) {
			foreach (Process.Manager.DrawData drawData in drawDataList) {
				List<Location> locationList = drawData.route.GetLocationList ();
				int count = locationList.Count;

				for (int i = 1; i < count; i++) {
					Location location = locationList [i];

					if (location == drawData.request.GetPickupLocation ()) {
						Line line = GetProcessLine ();
						line.SetUpGreen (locationList, i - 1);

						if (i + 1 < count) {
							line = GetProcessLine();
							line.SetUpGreen (locationList, i);
						}
					}
				}
			}
		}

		private Line GetProcessLine() {
			Line line = GetLine ();
			processLineList.Add (line);
			return line;
		}

		private Line GetLine() {
			return Instantiate (linePrefab).GetComponent<Line> ();
		}

		private void HighLightVehicle(Process.Manager.Vehicle vehicle) {
			List<Location> locationList = vehicle.GetRoute().GetLocationList ();

			for (int i = 0; i < locationList.Count - 1; i++) {
				Line line = GetLine();
				line.SetUp (locationList, i);
				highLightLineList.Add (line);
			}
		}

		public void Fade() {
			foreach (Line line in processLineList) 
				line.Fade ();
		}

		public void Normal() {
			foreach (Line line in processLineList) 
				line.Normal ();

			foreach (Line line in highLightLineList) line.Destroy ();

			highLightLineList.Clear ();
		}

		public void HighLight(Process.Manager.Vehicle vehicle) {
			Fade ();
			HighLightVehicle (vehicle);
		}

		public void HighLight(Process.Manager.Solution.Depot depot) {
			Fade ();

			foreach (Process.Manager.Vehicle vehicle in depot.GetVehicleList()) 
				HighLightVehicle (vehicle);
		}
	}
}