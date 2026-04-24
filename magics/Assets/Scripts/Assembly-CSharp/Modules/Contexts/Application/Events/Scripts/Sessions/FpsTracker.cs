using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Application.Events.Scripts.Sessions
{
	// Token: 0x02000BF6 RID: 3062
	public class FpsTracker : MonoBehaviour
	{
		// Token: 0x06006B47 RID: 27463 RVA: 0x000229F6 File Offset: 0x00020BF6
		private void Awake()
		{
		}

		// Token: 0x06006B48 RID: 27464 RVA: 0x000229F8 File Offset: 0x00020BF8
		private void Update()
		{
		}

		// Token: 0x06006B49 RID: 27465 RVA: 0x000229FA File Offset: 0x00020BFA
		public int GetLast30SecondSpikeCount()
		{
			return 0;
		}

		// Token: 0x06006B4A RID: 27466 RVA: 0x000229FD File Offset: 0x00020BFD
		public int GetLast30SecondAverageFps()
		{
			return 0;
		}

		// Token: 0x04003DB3 RID: 15795
		private const float TimeWindow = 30f;

		// Token: 0x04003DB4 RID: 15796
		private const int FpsSpikeThreshold = 25;

		// Token: 0x04003DB5 RID: 15797
		private Queue<float> _fpsSamples;

		// Token: 0x04003DB6 RID: 15798
		private Queue<float> _sampleTimestamps;

		// Token: 0x04003DB7 RID: 15799
		private int _last30SecondSpykeCount;

		// Token: 0x04003DB8 RID: 15800
		private int _last30SecondAvarageFps;
	}
}
