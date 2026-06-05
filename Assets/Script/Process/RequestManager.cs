using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process {
	public class RequestManager : MonoBehaviour {
		public static RequestManager Instance;

		private List<Process.Manager.Request> requestList;

		private void Awake() {
			Instance = this;
			requestList = new List<Process.Manager.Request> ();
		}

		public void Add(Process.Manager.Request request) {
			requestList.Add (request);
		}

		public List<Process.Manager.Request> GetRequestList() {
			return requestList;
		}

		public void HighLight(Process.Manager.Request highLightRequest) {
			foreach (Process.Manager.Request request in requestList)
				if (request != highLightRequest)
					request.Fade ();
				else
					request.HighLight ();
		}

		public void Normal() {
			foreach (Process.Manager.Request request in requestList)
				request.Normal ();
		}

		public void Fade() {
			foreach (Process.Manager.Request request in requestList)
				request.Fade ();
		}
	}
}