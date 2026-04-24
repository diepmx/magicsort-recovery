using System;
using DG.Tweening;
using Modules.Infrastructure.Common.Scripts.DoTweenHelper;
using TMPro;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001BD RID: 445
	public class TextMeshProFadeable : Fadeable
	{
		// Token: 0x06000AE1 RID: 2785 RVA: 0x0000465C File Offset: 0x0000285C
		public override void SetFadeInstantly(float alpha)
		{
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0000465E File Offset: 0x0000285E
		public override Tween GetFadeTween(FloatOptions floatOptions)
		{
			return null;
		}

		// Token: 0x040005B1 RID: 1457
		[SerializeField]
		private TextMeshPro _textMeshPro;
	}
}
