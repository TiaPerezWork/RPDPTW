using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Manager {
	public class Manager_ : MonoBehaviour {
		private const int DESTROY_COUNT = 3;
		private const int REPAIR_COUNT = 2;
		private const int REQUEST_COUNT = 10;
		private const float MAX = 30;

		public static Manager_ Instance;

		public event EventHandler OnRandom;
		public event EventHandler OnWorst;
		public event EventHandler OnGreedy;
		public event EventHandler OnRegret;
		public event EventHandler OnUpdate;
		public event EventHandler OnCreate;
		public event EventHandler OnFinish;
		public event EventHandler<OnImproveEventArgs> OnImprove;

		public class OnImproveEventArgs : EventArgs {
			public int destroyIndex;
			public int[] destroyWeightArray;
			public int repairIndex;
			public int[] repairWeightArray;
		}

		public event EventHandler OnRelated;

		[SerializeField] private int maxIterationCount = 500;
		[SerializeField] private GameObject locationPrefab;
		[SerializeField] private GameObject depotPrefab;

		private bool started = false;
		private bool paused = false;
		private bool finished = false;
		private int speed = 1;
		private int iterationCount;
		private float timer;
		private StepType stepType;
		private List<VehicleType> vehicleTypeList;
		private Process.Manager.Solution.Solution_ bestSolution;
		private Process.Manager.Solution.Solution_ currentSolution;
		private Process.Manager.Solution.Solution_ temporarySolution;
		private int[] destroyWeightArray;
		private int destroyIndex;
		private int[] repairWeightArray;
		private int repairIndex;
		private float temperature;
		private float rate;

		private void Awake() {
			Instance = this;
			vehicleTypeList = new List<VehicleType> ();
			ResetTimer ();
			stepType = StepType.Create;
			destroyWeightArray = new int[DESTROY_COUNT];

			for (int i = 0; i < destroyWeightArray.Length; i++)
				destroyWeightArray [i] = 1;

			repairWeightArray = new int[REPAIR_COUNT];

			for (int i = 0; i < repairWeightArray.Length; i++)
				repairWeightArray [i] = 1;
			
			rate = 0.9995f;
		}

		private void Update() {
			if (!started) return;

			if (paused) return;

			if (finished) return;

			timer -= Time.deltaTime * speed;

			if (timer <= 0) Step ();
		}

		private void Step() {
			ResetTimer ();

			switch (stepType) {
			case StepType.Create:
				temporarySolution = new Process.Manager.Solution.Solution_ (currentSolution);
				OnCreate.Invoke (this, EventArgs.Empty);
				stepType = StepType.Destroy;
				break;
			case StepType.Destroy:
				if (!temporarySolution.HaveAssignedRequest ()) {
					stepType = StepType.Repair;
					break;
				}

				List<Request> assignedRequestList = temporarySolution.GetAssignedRequestList ();
				int count = Mathf.CeilToInt (UnityEngine.Random.Range (REQUEST_COUNT * 0.1f, REQUEST_COUNT * 0.4f) * (1 - ((float)iterationCount / maxIterationCount)));
				float total = 0;

				for (int i = 0; i < DESTROY_COUNT; i++)
					total += destroyWeightArray [i];

				float random = UnityEngine.Random.Range (0f, total);

				for (int i = 0; i < DESTROY_COUNT; i++) {
					int weight = destroyWeightArray [i];

					if (weight >= random) {
						destroyIndex = i;
						break;
					} else
						random -= weight;
				}

				switch (destroyIndex) {
				case 0:
					while (count > 0) {
						count--;
						int index = UnityEngine.Random.Range (0, assignedRequestList.Count);
						Remove (assignedRequestList [index]);
						assignedRequestList.RemoveAt (index);
					}

					OnRandom.Invoke (this, EventArgs.Empty);
					break;
				case 1:
					while (count > 0) {
						count--;
						Request worstRequest = null;
						float worstCost = 0;

						foreach (Request request in assignedRequestList) {
							Process.Manager.Solution.Solution_ evaluationSolution = new Process.Manager.Solution.Solution_ (temporarySolution);
							evaluationSolution.RemoveRequest (request);
							evaluationSolution.Update ();
							float cost = evaluationSolution.GetCost ();

							if (worstRequest == null || cost > worstCost) {
								worstRequest = request;
								worstCost = cost;
							}
						}

						Remove (worstRequest);
						assignedRequestList.Remove (worstRequest);
					}

					OnWorst.Invoke (this, EventArgs.Empty);
					break;
				case 2:
					if (count > 0) {
						Request request = assignedRequestList [UnityEngine.Random.Range (0, assignedRequestList.Count)];
						List<float> relateList = new List<float> ();

						foreach (Request iterateRequest in assignedRequestList) 
							relateList.Add(iterateRequest.GetRelate(request));

						while (count > 0) {
							float maxRelate = relateList [0];
							int index = 0;

							for (int i = 1; i < relateList.Count; i++) {
								float relate = relateList [i];

								if (relate > maxRelate) {
									maxRelate = relate;
									index = i;
								}
							}

							Remove (assignedRequestList[index]);
							assignedRequestList.RemoveAt(index);
							relateList.RemoveAt (index);
							count--;
						}
					}

					break;
				}

				stepType = StepType.Repair;
				break;
			case StepType.Repair:
				List<Request> requestList = temporarySolution.GetUnassignedRequestList ();
				List<DrawData> drawDataList = new List<DrawData> ();
				total = 0;

				for (int i = 0; i < REPAIR_COUNT; i++)
					total += destroyWeightArray [i];

				random = UnityEngine.Random.Range (0f, total);

				for (int i = 0; i < REPAIR_COUNT; i++) {
					int weight = destroyWeightArray [i];

					if (weight > random) {
						repairIndex = i;
						break;
					} else random -= weight;
				}

				switch (repairIndex) {
				case 0:
					for (int i = 0; i < requestList.Count; i++) {
						Request request = requestList [i];
						List<InsertOption> insertOptionList = GetInsertOptionList (temporarySolution, request);

						if (insertOptionList.Count > 0) {
							DrawData drawData;
							insertOptionList [0].Insert (request, out drawData);
							drawDataList.Add (drawData);
							requestList.RemoveAt (i);
							i--;
						}
					}

					OnGreedy.Invoke (this, EventArgs.Empty);
					break;
				case 1:
					while (requestList.Count > 0) {
						List<RegretScore> regretScoreList = new List<RegretScore> ();

						for (int i = 0; i < requestList.Count; i++) {
							Request request = requestList [i];
							List<InsertOption> insertOptionList = GetInsertOptionList (temporarySolution, request);

							if (insertOptionList.Count == 0)
								continue;

							float regret = 0;

							if (insertOptionList.Count >= 2)
								regret = insertOptionList [1].GetCost () - insertOptionList [0].GetCost ();

							regretScoreList.Add (new RegretScore (request, i, regret, insertOptionList [0]));
						}

						for (int i = 0; i < regretScoreList.Count; i++) {
							float maxRegret = regretScoreList [i].GetRegret ();
							int maxIndex = i;

							for (int j = i + 1; j < regretScoreList.Count; j++) {
								float regret = regretScoreList [j].GetRegret ();

								if (regret < maxRegret) {
									maxRegret = regret;
									maxIndex = j;
								}
							}

							RegretScore swappingRegretScore = regretScoreList [maxIndex];
							regretScoreList [maxIndex] = regretScoreList [i];
							regretScoreList [i] = swappingRegretScore;
						}

						if (regretScoreList.Count == 0)
							return;

						RegretScore regretScore = regretScoreList [0];
						DrawData drawData = null;
						regretScore.Insert (out drawData);
						drawDataList.Add (drawData);
						requestList.RemoveAt (regretScore.GetRequestIndex ());
					}

					OnRegret.Invoke (this, EventArgs.Empty);
					break;
				}

				LineManager.Instance.Insert (drawDataList);
				stepType = StepType.Update;
				break;
			case StepType.Update:
				temporarySolution.Update ();
				float temporaryCost = temporarySolution.GetCost ();

				if (temporaryCost < currentSolution.GetCost () ||
					temporaryCost > currentSolution.GetCost () && 
						UnityEngine.Random.Range (0f, 1f) < Mathf.Exp ((currentSolution.GetCost () - temporaryCost) / temperature)
				) 
				{
					currentSolution = temporarySolution;

					if (iterationCount > 0)
						destroyWeightArray [destroyIndex]++;

					repairWeightArray [repairIndex]++;

					if (temporaryCost < bestSolution.GetCost ()) {
						bestSolution = temporarySolution;

						if (iterationCount > 0)
							destroyWeightArray [destroyIndex] += 2;
						
						repairWeightArray [repairIndex] += 2;
					}

					OnImprove.Invoke (this, new OnImproveEventArgs {
						destroyIndex = destroyIndex,
						destroyWeightArray = destroyWeightArray,
						repairIndex = repairIndex,
						repairWeightArray = repairWeightArray
					});
				}

				iterationCount++;
				temperature *= rate;

				if (iterationCount == 1) 
					temperature = -(bestSolution.GetCost () * 0.05f) / Mathf.Log (0.5f);

				OnUpdate.Invoke (this, EventArgs.Empty);

				if (iterationCount < maxIterationCount)
					stepType = StepType.Create;
				else {
					finished = true;
					OnFinish.Invoke (this, EventArgs.Empty);
					stepType = StepType.Finished;
				}

				break;
			}
		}

		private void Remove(Request request) {
			temporarySolution.RemoveRequest (request);
			LineManager.Instance.TurnRed (request);
			request.TurnRed ();
		}

		private static List<InsertOption> GetInsertOptionList(Process.Manager.Solution.Solution_ solution, Request request) {
			List<InsertOption> insertOptionList = new List<InsertOption> ();

			foreach (Vehicle vehicle in solution.GetVehicleList()) {
				Route route = vehicle.GetRoute ();
				List<Location> locationList = route.GetLocationList ();
				VehicleType vehicleVehicleType = vehicle.GetVehicleType ();
				VehicleType requestVehicleType = request.GetVehicleType ();
				float penalty = 0;

				if (vehicleVehicleType != requestVehicleType) penalty = 100;

				float cost = route.GetCost (vehicleVehicleType);

				if (locationList.Count == 1) {
					locationList.Add (request.GetPickupLocation ());
					locationList.Add (request.GetDeliverLocation());
					float newCost = route.GetCost (vehicleVehicleType) + penalty;
					insertOptionList.Add (new InsertOption (newCost - cost, route, 1, 2));
					locationList.RemoveAt (1);
					locationList.RemoveAt (1);
				}
				else if (locationList.Count > 1) {
					for (int i = 1; i < locationList.Count; i++) {
						locationList.Insert (i, request.GetPickupLocation ());

						for (int j = i + 1; j < locationList.Count; j++) {
							locationList.Insert (j, request.GetDeliverLocation ());
							float newCost = route.GetCost (vehicleVehicleType) + penalty;
							insertOptionList.Add (new InsertOption (newCost - cost, route, i, j));
							locationList.RemoveAt (j);
						}

						locationList.RemoveAt (i);
					}
				}
			}

			for (int i = 0; i < insertOptionList.Count; i++) {
				float minCost = insertOptionList [i].GetCost();
				int minIndex = i;

				for (int j = i + 1; j < insertOptionList.Count; j++) {
					float cost = insertOptionList [j].GetCost();

					if (cost < minCost) {
						minCost = cost;
						minIndex = j;
					}
				}

				InsertOption swapInsertOption = insertOptionList [minIndex];
				insertOptionList [minIndex] = insertOptionList [i];
				insertOptionList [i] = swapInsertOption;
			}

			return insertOptionList;
		}

		private float GetRandom(float distance) {
			return UnityEngine.Random.Range (0, distance * 5);
		}

		private void ResetTimer() {
			float maxTimer = 1f;
			timer = maxTimer;
		}

		public void StartProcess(bool[] boolArray) {
			bool cvrp = boolArray [1];
			bool sdvrp = boolArray [3];
			int[] vehicleTypeCountArray = new int[3];

			if (cvrp || sdvrp) {
				vehicleTypeList.Add (new VehicleType ("Mini", 10));
				vehicleTypeList.Add (new VehicleType ("Medium", 20));
				vehicleTypeList.Add (new VehicleType ("Large", 50));
			}

			for (int i = 0; i < REQUEST_COUNT; i++) {
				Location pickupLocation = Instantiate (locationPrefab).GetComponent<Location>();
				pickupLocation.Random (MAX);
				Location deliverLocation = Instantiate (locationPrefab).GetComponent<Location>();
				deliverLocation.Random (MAX);
				TimeWindow pickUpTimeWindow = null;
				TimeWindow deliverTimeWindow = null;
				bool vrptw = boolArray [0];

				if (vrptw) {
					float distance = MAX * 2 * Mathf.Sqrt (2);
					float pickUp = UnityEngine.Random.Range (0, distance);
					float deliver = pickUp + GetRandom (distance);

					pickUpTimeWindow = new TimeWindow (
						pickUp,
						pickUp + distance
					);

					deliverTimeWindow = new TimeWindow (
						deliver,
						deliver + distance
					);
				}

				int load = 0;
				float serviceTime = 0f;

				if (cvrp) {
					load = UnityEngine.Random.Range (1, 11);
					serviceTime = load;
				}

				VehicleType vehicletype = null;

				if (sdvrp) {
					int vehicleTypeIndex = UnityEngine.Random.Range (0, vehicleTypeList.Count);
					vehicletype = vehicleTypeList [vehicleTypeIndex];
					vehicleTypeCountArray [vehicleTypeIndex]++;
				}

				RequestManager.Instance.Add (new Request (
					pickupLocation,
					deliverLocation,
					pickUpTimeWindow,
					deliverTimeWindow,
					load,
					serviceTime,
					vehicletype
				));
			}

			int depotCount = 1;
			bool mdvrp = boolArray [2];

			if (mdvrp) depotCount = 2;

			for (int i = 0; i < depotCount; i++) {
				Depot depot = Instantiate (depotPrefab).GetComponent<Depot> ();
				bool ovrp = boolArray [4];
				depot.Random (MAX, Mathf.CeilToInt (REQUEST_COUNT / depotCount), vehicleTypeCountArray, vehicleTypeList, sdvrp, ovrp);
				DepotManager.Instance.Add (depot);
			}

			started = true;
			currentSolution = new Process.Manager.Solution.Solution_ ();
			bestSolution = currentSolution;
			temperature = 0;
		}

		public void Pause() {
			paused = true;
		}

		public bool Paused() {
			return paused;
		}

		public void Resume() {
			paused = false;
			ResetTimer ();
		}

		public Process.Manager.Solution.Depot GetDepot(int index) {
			return GetDepotList()[index];
		}

		public List<Solution.Depot> GetDepotList() {
			if (!finished)
				if (temporarySolution != null)
					return temporarySolution.GetDepotList ();

			return bestSolution.GetDepotList ();
		}

		public void Add() {
			switch (speed) {
			case 1:
				speed = 5;
				break;
			case 5:
				speed = 10;
				break;
			case 10:
				speed = 50;
				break;
			case 50:
				speed = 100;
				break;
			}
		}

		public void Reduce() {
			switch (speed) {
			case 5:
				speed = 1;
				break;
			case 10:
				speed = 5;
				break;
			case 50:
				speed = 10;
				break;
			case 100:
				speed = 50;
				break;
			}
		}

		public int GetSpeed() {
			return speed;
		}

		public void Next() {
			Step ();
		}

		public void GetData(out int count, out int maxCount, out float temperature, out float currentCost, out float bestCost) {
			count = this.iterationCount;
			maxCount = this.maxIterationCount;
			temperature = this.temperature;
			currentCost = currentSolution.GetCost ();
			bestCost = bestSolution.GetCost ();
		}

		public List<Route> GetTemporaryRouteList() {
			return temporarySolution.GetRouteList ();
		}

		public List<Route> GetBestRouteList() {
			return bestSolution.GetRouteList ();
		}
	}
}