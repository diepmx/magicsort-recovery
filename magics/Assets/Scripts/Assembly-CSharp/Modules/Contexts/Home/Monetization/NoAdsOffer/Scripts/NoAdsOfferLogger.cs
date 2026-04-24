using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts
{
	// Token: 0x020007E5 RID: 2021
	public static class NoAdsOfferLogger
	{
		// Token: 0x06004081 RID: 16513 RVA: 0x0001533B File Offset: 0x0001353B
		[Conditional("NLOGGER")]
		[HideInCallstack]
		public static void Log(string Message, [CallerFilePath] string filePath = "")
		{
		}

		// Token: 0x06004082 RID: 16514 RVA: 0x0001533D File Offset: 0x0001353D
		[Conditional("NLOGGER")]
		[HideInCallstack]
		public static void LogError(string Message, [CallerFilePath] string filePath = "")
		{
		}

		// Token: 0x06004083 RID: 16515 RVA: 0x0001533F File Offset: 0x0001353F
		[HideInCallstack]
		[Conditional("NLOGGER")]
		public static void LogWarning(string Message, [CallerFilePath] string filePath = "")
		{
		}
	}
}
