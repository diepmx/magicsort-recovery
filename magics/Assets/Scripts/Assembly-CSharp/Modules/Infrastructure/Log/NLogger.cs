using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Modules.Infrastructure.Network.Http;
using UnityEngine;

namespace Modules.Infrastructure.Log
{
	// Token: 0x0200011E RID: 286
	public static class NLogger
	{
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00003B45 File Offset: 0x00001D45
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x00003B4C File Offset: 0x00001D4C
		public static bool IsEnabled { get; set; }

		// Token: 0x06000742 RID: 1858 RVA: 0x00003B54 File Offset: 0x00001D54
		[Conditional("NLOGGER")]
		public static void Log(string message)
		{
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00003B56 File Offset: 0x00001D56
		[Conditional("NLOGGER")]
		public static void LogError(string message)
		{
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00003B58 File Offset: 0x00001D58
		[Conditional("NLOGGER")]
		public static void LogError(string message, string info)
		{
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00003B5A File Offset: 0x00001D5A
		[Conditional("NLOGGER")]
		public static void LogException(Exception exception, UnityEngine.Object context)
		{
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00003B5C File Offset: 0x00001D5C
		[Conditional("NLOGGER")]
		public static void LogException(Exception exception)
		{
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00003B5E File Offset: 0x00001D5E
		[Conditional("NLOGGER")]
		public static void Log(string serviceName, string methodName, string messaage)
		{
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00003B60 File Offset: 0x00001D60
		[Conditional("NLOGGER")]
		public static void LogWithMethodName(string message, [CallerMemberName] string memberName = "", [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0)
		{
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00003B62 File Offset: 0x00001D62
		[Conditional("NLOGGER")]
		public static void LogHttpError(HttpRequestModel httpRequestModel)
		{
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00003B64 File Offset: 0x00001D64
		[Conditional("NLOGGER")]
		public static void LogDictionary(IDictionary<string, object> dictionary, int depth)
		{
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00003B66 File Offset: 0x00001D66
		[Conditional("NLOGGER")]
		public static void LogWarning(string warning)
		{
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00003B68 File Offset: 0x00001D68
		[Conditional("NLOGGER")]
		public static void LogWarning(string warning, UnityEngine.Object context)
		{
		}
	}
}
