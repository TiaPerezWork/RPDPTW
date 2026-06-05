using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Manual {
	public class Manager : MonoBehaviour {
		private const int DESTROY_COUNT = 3;
		private const int REPAIR_COUNT = 2;

		public static Manager Instance;

		public event EventHandler<OnFinishEventArgs> OnFinish;

		public class OnFinishEventArgs : EventArgs {
			public string log;
		}

		public event EventHandler<OnIterateEventArgs> OnIterate;

		public class OnIterateEventArgs : EventArgs {
			public int index;
			public int count;
		}

		private int requestCount;
		private int depotCount;
		private int iterateCount;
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
		private bool start = false;
		private bool finish = false;
		private string log;
		private List<Depot> depotList;

		private void Awake() {
			Instance = this;
		}

		private void Update() {
			if (!start || finish)
				return;

			if (index == iterateCount) {
				log += "\n\nFinal solution:" + bestSolution.GetLog ();

				OnFinish.Invoke (this, new OnFinishEventArgs {
					log = log
				});

				finish = true;
				return;
			}

			log += "\n\n" + (index + 1) + "/" + iterateCount;
			temporarySolution = new Solution (currentSolution);
			float total = 0;
			float random = 0;
			int destroyIndex = 0;

			if (temporarySolution.GetCount () < this.requestList.Count) {
				List<Request> assignedRequestList = temporarySolution.GetAssignedRequestList ();
				int count = Mathf.CeilToInt (UnityEngine.Random.Range(requestCount*0.1f, requestCount*0.4f) * (1 - ((float)index / iterateCount)));
				log += "\n\nDestroy" +
					"\n\tCount: " + count;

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
					log += "\n\tMethod: Random" +
						"\n\tRequest:";

					while (count > 0) {
						count--;
						int index = UnityEngine.Random.Range (0, assignedRequestList.Count);
						Remove (assignedRequestList [index]);
						log += " " + GetIndex (assignedRequestList [index]);
						assignedRequestList.RemoveAt (index);
					}

					break;
				case 1:
					log += "\n\tMethod: Worst" +
						"\n\tRequest:";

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
						log += " " + GetIndex (worstRequest);
						assignedRequestList.Remove (worstRequest);
					}

					break;
				case 2:
					log += "\n\tMethod: Related" +
						"\n\tPivot:";

					if (count > 0) {
						Request request = assignedRequestList [UnityEngine.Random.Range (0, assignedRequestList.Count)];
						log += " " + GetIndex (request);
						List<float> relateList = new List<float> ();

						foreach (Request iterateRequest in assignedRequestList) 
							relateList.Add(iterateRequest.GetRelate(request));

						log += "\n\tRequest:";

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

							log += " " + GetIndex (assignedRequestList [index]);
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
				log += "\n\nRepair" +
					"\n\tMethod: Greedy" +
					"\n\tInsert index:";

				for (int i = 0; i < requestList.Count; i++) {
					Request request = requestList [i];
					List<InsertOption> insertOptionList = GetInsertOptionList (temporarySolution, request);

					if (insertOptionList.Count > 0) {
						InsertOption insertOption = insertOptionList [0];
						insertOption.Insert (request);
						requestList.RemoveAt (i);
						i--;
						log += "\n" + insertOption.GetLog ();
					}
				}

				break;
			case 1:
				log += "\n\nRepair" +
					"\n\tMethod: Regret" +
					"\n\tInsert:";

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
					log += "\n" + regretScore.GetLog ();
				}

				break;
			}

			temporarySolution.Update ();
			float temporaryCost = temporarySolution.GetCost ();
			float currentCost = currentSolution.GetCost ();
			float bestCost = bestSolution.GetCost ();

			log += "\n\nSolution cost:" +
				"\n\tTemporary: " + temporaryCost +
				"\n\tCurrent: " + currentCost + 
				"\n\tBest: " + bestCost;
			bool update = false;

			if (temporaryCost < currentCost) {
				update = true;
				log += "\n\nUpdate current solution (Lower cost)";
			}
			else if (temporaryCost > currentCost && UnityEngine.Random.Range (0f, 1f) < Mathf.Exp ((currentSolution.GetCost () - temporaryCost) / temperature))
			{
				update = true;
				log += "\n\nUpdate current solution (Simulated annealing)";
			}

			if (update) {
				currentSolution = temporarySolution;

				if (index > 0)
					destroyWeightArray [destroyIndex]++;

				repairWeightArray [repairIndex]++;

				if (temporaryCost < bestCost) {
					bestSolution = temporarySolution;

					if (index > 0)
						destroyWeightArray [destroyIndex] += 2;

					repairWeightArray [repairIndex] += 2;
					log += "\n\nUpdate best solution";
				}

				log += "\n\nUpdate weight:" +
					"\n\tDestroy weight:" +
					"\n\t\tRandom: " + destroyWeightArray [0] +
					"\n\t\tWorst: " + destroyWeightArray [1] +
					"\n\t\tRelated: " + destroyWeightArray [2] +
					"\n\tRepair weight:" +
					"\n\t\tGreedy: " + repairWeightArray[0] +
					"\n\t\tRegret: " + repairWeightArray[1];
			}

			temperature *= rate;

			if (index == 0) 
				temperature = -(bestSolution.GetCost () * 0.05f) / Mathf.Log (0.5f);

			log += "\n\nTemperature: " + temperature;
			index++;

			OnIterate.Invoke (this, new OnIterateEventArgs {
				index = index,
				count = iterateCount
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

		public void Input(string[] contentArray) {
			int index = 0;
			int count = int.Parse (contentArray [index]);
			vehicleTypeList = new List<VehicleType> ();
			log = "Vehicle type list:";

			for (int i = 0; i < count; i++) {
				index++;
				vehicleTypeList.Add (new VehicleType (int.Parse (contentArray [index])));
				log += "\n\t" + i + ": " + contentArray [index];
			}

			requestList = new List<Request> ();
			index++;
			requestCount = int.Parse (contentArray [index]);
			log += "\n\nRequest list:";

			for (int i = 0; i < requestCount; i++) {
				Request request = new Request (
					                  vehicleTypeList [int.Parse (contentArray [index + 1])],
					                  int.Parse (contentArray [index + 2]),
					                  int.Parse (contentArray [index + 3]),
					                  int.Parse (contentArray [index + 4]),
					                  int.Parse (contentArray [index + 5]),
					                  int.Parse (contentArray [index + 6]),
					                  int.Parse (contentArray [index + 7]),
					                  int.Parse (contentArray [index + 8]),
					                  int.Parse (contentArray [index + 9]),
					                  int.Parse (contentArray [index + 10])
				                  );

				requestList.Add (request);				
				index += 10;
				log += "\n\t" + i + ":\n" + request.GetLog ();
			}

			depotList = new List<Depot> ();
			index++;
			depotCount = int.Parse (contentArray [index]);
			log += "\n\nDepot list:";

			for (int i = 0; i < depotCount; i++) {
				index++;
				int x = int.Parse (contentArray [index]);
				index++;
				int y = int.Parse (contentArray [index]);
				Location location = new Location (x, y);
				List<Vehicle> vehicleList = new List<Vehicle> ();
				index++;
				count = int.Parse (contentArray [index]);

				for (int j = 0; j < count; j++) {
					index++;

					vehicleList.Add(new Vehicle (
						vehicleTypeList[int.Parse (contentArray [index])],
						location
					));
				}

				Depot depot = new Depot (location, vehicleList);
				depotList.Add (depot);
				location.SetDepot (depot);
				log += "\n\t" + i + ":\n" + depot.GetLog ();
			}

			index++;
			iterateCount = int.Parse (contentArray [index]);
			bestSolution = new Solution (requestList, depotList);
			currentSolution = bestSolution;
			destroyWeightArray = new int[DESTROY_COUNT];

			for (int i = 0; i < destroyWeightArray.Length; i++)
				destroyWeightArray [i] = 1;

			repairWeightArray = new int[REPAIR_COUNT];

			for (int i = 0; i < repairWeightArray.Length; i++)
				repairWeightArray [i] = 1;

			start = true;
		}

		public List<Request> GetRequestList() {
			return requestList;
		}

		public int GetIndex(Request request) {
			for (int i = 0; i < requestList.Count; i++) 
				if (requestList [i] == request)
					return i;

			return 0;
		}

		public int GetIndex(Depot depot) {
			for (int i = 0; i < depotList.Count; i++) 
				if (depotList [i] == depot)
					return i;

			return 0;
		}

		public void GetIndex(Route route, out int depotIndex, out int vehicleIndex) {
			depotIndex = temporarySolution.GetIndex (route, out vehicleIndex);
		}
	}
}