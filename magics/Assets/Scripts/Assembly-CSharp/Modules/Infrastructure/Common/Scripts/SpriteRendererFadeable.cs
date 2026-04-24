using System;
using DG.Tweening;
using Modules.Infrastructure.Common.Scripts.DoTweenHelper;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001BC RID: 444
	public class SpriteRendererFadeable : Fadeable
	{
		// Token: 0x06000ADE RID: 2782 RVA: 0x0000464F File Offset: 0x0000284F
		public override void SetFadeInstantly(float alpha)
		{
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00004651 File Offset: 0x00002851
		public override Tween GetFadeTween(FloatOptions floatOptions)
		{
			return null;
		}

		// Token: 0x040005B0 RID: 1456
		[SerializeField]
		private SpriteRenderer _spriteRenderer;
	}
}
