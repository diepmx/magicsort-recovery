using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Common.Scripts
{
	// Token: 0x02000BFF RID: 3071
	public class InitDisplayer : MonoBehaviour
	{
		// Token: 0x06006C3E RID: 27710 RVA: 0x00022C48 File Offset: 0x00020E48
		public void Initialize()
		{
		}

		// Token: 0x06006C3F RID: 27711 RVA: 0x00022C4A File Offset: 0x00020E4A
		private void SubscribeSignals()
		{
		}

		// Token: 0x06006C40 RID: 27712 RVA: 0x00022C4C File Offset: 0x00020E4C
		private void UpdateDisplayedSignals()
		{
		}

		// Token: 0x06006C41 RID: 27713 RVA: 0x00022C4E File Offset: 0x00020E4E
		private void SetBit(int bit)
		{
		}

		// Token: 0x06006C63 RID: 27747 RVA: 0x00022C98 File Offset: 0x00020E98
		[CompilerGenerated]
		private void UpdateDisplayedSignals_CheckAndAppend(int bit, string signalName, ref object A_3)
		{
		}

		// Token: 0x04003DF5 RID: 15861
		[SerializeField]
		private TextMeshPro _textMesh;

		// Token: 0x04003DF6 RID: 15862
		private int _signalMask;

		// Token: 0x0200123F RID: 4671
		private static class SignalBits
		{
			// Token: 0x0400548B RID: 21643
			public const int ApplicationContextInstallerStartedSignal = 1;

			// Token: 0x0400548C RID: 21644
			public const int InstallRuntimeServicesStartedSignal = 2;

			// Token: 0x0400548D RID: 21645
			public const int InstallRuntimeServicesEndSignal = 4;

			// Token: 0x0400548E RID: 21646
			public const int SdkInitStartedSignal = 8;

			// Token: 0x0400548F RID: 21647
			public const int InitFirebaseStartSignal = 16;

			// Token: 0x04005490 RID: 21648
			public const int InitFirebaseEndSignal = 32;

			// Token: 0x04005491 RID: 21649
			public const int InitFirebaseEndWithFailSignal = 64;

			// Token: 0x04005492 RID: 21650
			public const int InitFirebaseEndWithTimeoutSignal = 128;

			// Token: 0x04005493 RID: 21651
			public const int GrandConfigFetchEndSignal = 256;

			// Token: 0x04005494 RID: 21652
			public const int LoginEndSignal = 512;

			// Token: 0x04005495 RID: 21653
			public const int LoginEndWithFailSignal = 1024;

			// Token: 0x04005496 RID: 21654
			public const int StartAdServiceInitializationSignal = 2048;

			// Token: 0x04005497 RID: 21655
			public const int EndAdServiceInitializationSignal = 4096;

			// Token: 0x04005498 RID: 21656
			public const int SdkInitCompletedSignal = 8192;

			// Token: 0x04005499 RID: 21657
			public const int InstallAppContextServicesEndSignal = 16384;

			// Token: 0x0400549A RID: 21658
			public const int SyncAndInitEndSignal = 32768;

			// Token: 0x0400549B RID: 21659
			public const int BootstrapApplicationContextStartedSignal = 65536;

			// Token: 0x0400549C RID: 21660
			public const int BootstrapApplicationContextEndSignal = 131072;

			// Token: 0x0400549D RID: 21661
			public const int ApplicationSceneToHomeSceneStartedSignal = 262144;

			// Token: 0x0400549E RID: 21662
			public const int LowMemorySignal = 524288;

			// Token: 0x0400549F RID: 21663
			public const int ReinstallSignal = 1048576;

			// Token: 0x040054A0 RID: 21664
			public const int NotificationsInitializedSignal = 2097152;

			// Token: 0x040054A1 RID: 21665
			public const int FacebookSdkInitializedSignal = 4194304;

			// Token: 0x040054A2 RID: 21666
			public const int UmpTimeOutSignal = 8388608;

			// Token: 0x040054A3 RID: 21667
			public const int UmpInitializationSkippedSignal = 16777216;

			// Token: 0x040054A4 RID: 21668
			public const int UmpStartSignal = 33554432;

			// Token: 0x040054A5 RID: 21669
			public const int UmpConsentAlreadyGatheredSignal = 67108864;

			// Token: 0x040054A6 RID: 21670
			public const int UmpConsentGatheredSignal = 134217728;

			// Token: 0x040054A7 RID: 21671
			public const int TermsAndConditionsAskedSignal = 268435456;

			// Token: 0x040054A8 RID: 21672
			public const int TermsAndConditionsAcceptedSignal = 536870912;

			// Token: 0x040054A9 RID: 21673
			public const int TermsAndConditionsAlreadyAcceptedSignal = 1073741824;

			// Token: 0x040054AA RID: 21674
			public const int BootstrapHomeContextStartedSignal = -2147483648;
		}
	}
}
