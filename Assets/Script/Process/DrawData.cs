using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Manager {
	public class DrawData {
		public Request request;
		public Route route;

		public DrawData(Request request, Route route) {
			this.request = request;
			this.route = route;
		}
	}
}