using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Manual {
	public class RegretScore {
		private Request request;
		private int requestIndex;
		private float regret;
		private InsertOption insertOption;

		public RegretScore(Request request, int requestIndex, float regret, InsertOption insertOption) {
			this.request = request;
			this.requestIndex = requestIndex;
			this.regret = regret;
			this.insertOption = insertOption;
		}

		public Request GetRequest() {
			return request;
		}

		public float GetRegret() {
			return regret;
		}

		public InsertOption GetInsertOption() {
			return insertOption;
		}

		public void Insert() {
			insertOption.Insert (request);
		}

		public int GetRequestIndex() {
			return requestIndex;
		}

		public string GetLog() {
			return insertOption.GetLog ();
		}
	}
}