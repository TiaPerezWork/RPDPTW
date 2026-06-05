using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Process.Manager {
	public class TimeWindow
	{
		private float begin;
		private float end;

		public TimeWindow (float start, float end)
		{
			this.begin = start;
			this.end = end;
		}

		public float GetBegin() {
			return begin;
		}

		public string GetString() {
			int begin = Mathf.FloorToInt (this.begin);
			int end = Mathf.FloorToInt (this.end);
			return "[" + begin + " - " + end + "]";
		}

		public float GetEnd() {
			return end;
		}

		public float GetRelate(TimeWindow timeWindow) {
			return Mathf.Abs(begin - timeWindow.begin) + Mathf.Abs(end - timeWindow.end);
		}
	}
}