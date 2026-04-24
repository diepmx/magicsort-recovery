using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Modules.Contexts.Application.Measurement
{
	// Token: 0x02000BA3 RID: 2979
	public class ElapsedTimeTracker
	{
		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x06006685 RID: 26245 RVA: 0x0002127B File Offset: 0x0001F47B
		public static ElapsedTimeTracker Instance
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06006686 RID: 26246 RVA: 0x0002127E File Offset: 0x0001F47E
		public void BeginMeasurement(string description)
		{
		}

		// Token: 0x06006687 RID: 26247 RVA: 0x00021280 File Offset: 0x0001F480
		public bool TryEndMeasurement(string description, out double elapsedSeconds)
		{
			elapsedSeconds = 0.0;
			return false;
		}

		// Token: 0x04003B5C RID: 15196
		private static ElapsedTimeTracker _instance;

		// Token: 0x04003B5D RID: 15197
		private Dictionary<string, (Stopwatch timer, string description)> _measurements;
	}
}
