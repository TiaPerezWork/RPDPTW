using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Manual {
	public class TimeWindow {
		private float begin;
		private float end;

		public TimeWindow (float begin, float end)
		{
			this.begin = begin;
			this.end = end;
		}

		public float GetBegin() {
			return begin;
		}

		public float GetEnd() {
			return end;
		}

		public string GetLog() {
			return "[" + begin + ", " + end + "]";
		}

		public float GetRelate(TimeWindow timeWindow) {
			return Mathf.Abs(begin - timeWindow.begin) + Mathf.Abs(end - timeWindow.end);
		}
	}
}