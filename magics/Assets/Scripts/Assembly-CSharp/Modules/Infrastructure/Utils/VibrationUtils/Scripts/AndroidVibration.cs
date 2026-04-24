using System;
using UnityEngine;

namespace Modules.Infrastructure.Utils.VibrationUtils.Scripts
{
	// Token: 0x020000C0 RID: 192
	public class AndroidVibration : IDisposable
	{
		// Token: 0x060004FB RID: 1275 RVA: 0x0000323E File Offset: 0x0000143E
		public void VibrateWaveform(long[] pattern, int[] amplitudes, int repeat)
		{
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00003240 File Offset: 0x00001440
		public void VibrateOneshot(long milliseconds, int amplitude)
		{
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00003242 File Offset: 0x00001442
		public void PerformHapticFeedback(int type)
		{
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00003244 File Offset: 0x00001444
		public void Dispose()
		{
		}

		// Token: 0x0400029B RID: 667
		private AndroidJavaObject _androidVibrationJavaObject;

		// Token: 0x0400029C RID: 668
		private IntPtr _performHapticFeedbackMethodId;

		// Token: 0x0400029D RID: 669
		private object[] _args;

		// Token: 0x0400029E RID: 670
		private jvalue[] _jniArgArray;
	}
}
