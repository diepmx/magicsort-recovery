using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Infrastructure.Utils.PlayIntegrityUtils.Scripts
{
	// Token: 0x020000C3 RID: 195
	public class AndroidPlayIntegrityCallback : AndroidJavaProxy
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000505 RID: 1285 RVA: 0x00003259 File Offset: 0x00001459
		// (remove) Token: 0x06000506 RID: 1286 RVA: 0x0000325B File Offset: 0x0000145B
		public event Action<string, string> OnTokenReceived
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000325D File Offset: 0x0000145D
		public AndroidPlayIntegrityCallback() : base((string)null)
		{
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00003266 File Offset: 0x00001466
		public void onTokenResult(string token, string error)
		{
		}
	}
}
