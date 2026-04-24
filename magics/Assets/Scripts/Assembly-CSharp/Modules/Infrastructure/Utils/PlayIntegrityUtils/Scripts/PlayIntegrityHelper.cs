using System;
using UnityEngine;

namespace Modules.Infrastructure.Utils.PlayIntegrityUtils.Scripts
{
	// Token: 0x020000C4 RID: 196
	public static class PlayIntegrityHelper
	{
		// Token: 0x06000509 RID: 1289 RVA: 0x00003268 File Offset: 0x00001468
		public static void RequestToken(string noncePlain, Action<string, string> callback)
		{
		}

		// Token: 0x040002A3 RID: 675
		private const string UtilClass = "com.grandgames.integrity.PlayIntegrityUtil";

		// Token: 0x040002A4 RID: 676
		private static AndroidJavaObject _util;

		// Token: 0x040002A5 RID: 677
		private static AndroidPlayIntegrityCallback _callback;
	}
}
