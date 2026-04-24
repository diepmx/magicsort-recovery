using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Infrastructure.Utils.TermsAndConditionsUtils.Scripts
{
	// Token: 0x020000C1 RID: 193
	public class AndroidTermsAndConditionsCallback : AndroidJavaProxy
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060004FF RID: 1279 RVA: 0x00003246 File Offset: 0x00001446
		// (remove) Token: 0x06000500 RID: 1280 RVA: 0x00003248 File Offset: 0x00001448
		public event Action<int> OnCallbackEvent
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

		// Token: 0x06000501 RID: 1281 RVA: 0x0000324A File Offset: 0x0000144A
		public AndroidTermsAndConditionsCallback() : base((string)null)
		{
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00003253 File Offset: 0x00001453
		public void onCallback(int clickedChoice)
		{
		}
	}
}
