using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Graph {
	public class Manager : MonoBehaviour {
		private const int DESTROY_COUNT = 3;
		private const int REPAIR_COUNT = 2;

		public static Manager Instance;

		public event EventHandler<OnIterateEventArgs> OnIterate;
		public class OnIterateEventArgs : EventArgs {
			public int index;
			public float currentCost;
			public float bestCost;
		}

		[SerializeField] private int requestCount;
		[SerializeField] private int depotCount;
		[SerializeField] private int iterateCount;

		private List<VehicleType> vehicleTypeList;
		private List<Request> requestList;
		private Solution bestSolution;
		private Solution currentSolution;
		private Solution temporarySolution;
		private int index;
		private int[] destroyWeightArray;
		private int[] repairWeightArray;
		private float temperature;
		private float rate = 0.99f;

		private void Awake() {
			Instance = this;
			vehicleTypeList = new List<VehicleType> ();
			vehicleTypeList.Add (new VehicleType (10));
			vehicleTypeList.Add (new VehicleType (20));
			vehicleTypeList.Add (new VehicleType (30));
			vehicleTypeList.Add (new VehicleType (40));
			vehicleTypeList.Add (new VehicleType (50));
			requestList = new List<Request> ();
			int[] countArray = new int[5];

			for (int i = 0; i < requestCount; i++) {
				int vehicleTypeIndex = UnityEngine.Random.Range (0, vehicleTypeList.Count);
				countArray [vehicleTypeIndex]++;
				requestList.Add (new Request(vehicleTypeList [vehicleTypeIndex]));
			}

			List<Depot> depotList = new List<Depot> ();

			for (int i = 0; i < depotCount; i++) {
				depotList.Add (new Depot (
					Mathf.CeilToInt (requestCount / depotCount),
					countArray,
					vehicleTypeList
				));
			}

			bestSolution = new Solution (requestList, depotList);
			currentSolution = bestSolution;
			destroyWeightArray = new int[DESTROY_COUNT];

			for (int i = 0; i < destroyWeightArray.Length; i++)
				destroyWeightArray [i] = 1;

			repairWeightArray = new int[REPAIR_COUNT];

			for (int i = 0; i < repairWeightArray.Length; i++)
				repairWeightArray [i] = 1;
		}

		public void Update() {
			if (index == iterateCount)
				return;

			temporarySolution = new Solution (currentSolution);
			float total = 0;
			float random = 0;
			int destroyIndex = 0;

			if (temporarySolution.GetCount () < this.requestList.Count) {
				List<Request> assignedRequestList = temporarySolution.GetAssignedRequestList (this.requestList);
				int count = Mathf.CeilToInt (UnityEngine.Random.Range(requestCount*0.1f, requestCount*0.4f) * (1 - ((float)index / iterateCount)));

				for (int i = 0; i < DESTROY_COUNT; i++)
					total += destroyWeightArray [i];

				random = UnityEngine.Random.Range (0f, total);

				for (int i = 0; i < DESTROY_COUNT; i++) {
					int weight = destroyWeightArray [i];

					if (weight >= random) {
						destroyIndex = i;
						break;
					} else random -= weight;
				}

				switch (destroyIndex) {
				case 0:
					while (count > 0) {
						count--;
						int index = UnityEngine.Random.Range (0, assignedRequestList.Count);
						Remove (assignedRequestList [index]);
						assignedRequestList.RemoveAt (index);
					}

					break;
				case 1:
					while (count > 0) {
						count--;
						Request worstRequest = null;
						float worstCost = 0;

						foreach (Request request in assignedRequestList) {
							Solution evaluationSolution = new Solution (temporarySolution);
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
			}

			List<Request> requestList = temporarySolution.GetRequestList();
			total = 0;

			for (int i = 0; i < REPAIR_COUNT; i++)
				total += destroyWeightArray [i];

			random = UnityEngine.Random.Range (0f, total);
			int repairIndex = 0;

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
						insertOptionList [0].Insert (request);
						requestList.RemoveAt (i);
						i--;
					}
				}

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
					regretScore.Insert ();
					requestList.RemoveAt (regretScore.GetRequestIndex ());
				}

				break;
			}

			temporarySolution.Update ();
			float temporaryCost = temporarySolution.GetCost ();

			if (temporaryCost <= currentSolution.GetCost () ||
				UnityEngine.Random.Range (0f, 1f) < Mathf.Exp ((currentSolution.GetCost () - temporaryCost) / temperature)
			) 
			{
				currentSolution = temporarySolution;

				if (index > 0)
					destroyWeightArray [destroyIndex]++;

				repairWeightArray [repairIndex]++;

				if (temporaryCost < bestSolution.GetCost ()) {
					bestSolution = temporarySolution;

					if (index > 0)
						destroyWeightArray [destroyIndex] += 2;
					
					repairWeightArray [repairIndex] += 2;
				}
			}

			temperature *= rate;

			if (index == 0) 
				temperature = -(bestSolution.GetCost () * 0.05f) / Mathf.Log (0.5f);

			index++;

			OnIterate.Invoke (this, new OnIterateEventArgs {
				index = this.index,
				currentCost = currentSolution.GetCost(),
				bestCost = bestSolution.GetCost()
			});
		}

		private static List<InsertOption> GetInsertOptionList(Solution solution, Request request) {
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

		private void Remove(Request request) {
			temporarySolution.RemoveRequest (request);
		}

		public int GetCount() {
			return iterateCount;
		}
	}
}