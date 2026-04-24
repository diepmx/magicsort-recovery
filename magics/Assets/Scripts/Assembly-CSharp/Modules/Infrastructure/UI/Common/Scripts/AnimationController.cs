using System;
using EasyButtons;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts
{
	// Token: 0x02000153 RID: 339
	public class AnimationController : MonoBehaviour
	{
		// Token: 0x06000814 RID: 2068 RVA: 0x00003DEB File Offset: 0x00001FEB
		[Button]
		public void PlayAnimatorAnimation()
		{
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00003DED File Offset: 0x00001FED
		public void OnAnimationEnd()
		{
		}

		// Token: 0x0400045C RID: 1116
		public Action OnAnimationEndAction;

		// Token: 0x0400045D RID: 1117
		public string StartAnimationKey;
	}
}
