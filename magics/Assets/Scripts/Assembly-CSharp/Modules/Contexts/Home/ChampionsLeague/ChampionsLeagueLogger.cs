using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague
{
	// Token: 0x02000AAA RID: 2730
	public static class ChampionsLeagueLogger
	{
		// Token: 0x06005CD2 RID: 23762 RVA: 0x0001E427 File Offset: 0x0001C627
		[HideInCallstack]
		[Conditional("NLOGGER")]
		public static void Log(string Message, [CallerFilePath] string filePath = "")
		{
		}

		// Token: 0x06005CD3 RID: 23763 RVA: 0x0001E429 File Offset: 0x0001C629
		[HideInCallstack]
		[Conditional("NLOGGER")]
		public static void LogError(string Message, [CallerFilePath] string filePath = "")
		{
		}

		// Token: 0x06005CD4 RID: 23764 RVA: 0x0001E42B File Offset: 0x0001C62B
		[HideInCallstack]
		[Conditional("NLOGGER")]
		public static void LogWarning(string Message, [CallerFilePath] string filePath = "")
		{
		}
	}
}
