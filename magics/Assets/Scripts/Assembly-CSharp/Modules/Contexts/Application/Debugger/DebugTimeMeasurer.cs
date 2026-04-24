using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Modules.Contexts.Application.Debugger
{
	// Token: 0x02000BF9 RID: 3065
	public static class DebugTimeMeasurer
	{
		// Token: 0x06006B60 RID: 27488 RVA: 0x00022A42 File Offset: 0x00020C42
		[Conditional("NLOGGER")]
		public static void BeginMeasure(string description)
		{
		}

		// Token: 0x06006B61 RID: 27489 RVA: 0x00022A44 File Offset: 0x00020C44
		private static string DescriptionAsId(string description)
		{
			return null;
		}

		// Token: 0x06006B62 RID: 27490 RVA: 0x00022A47 File Offset: 0x00020C47
		[Conditional("NLOGGER")]
		public static void EndMeasure(string description)
		{
		}

		// Token: 0x04003DC2 RID: 15810
		private static Dictionary<string, ValueTuple<double, string>> _measurements;
	}
}
