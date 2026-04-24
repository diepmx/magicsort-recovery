using System;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI
{
	// Token: 0x02000A23 RID: 2595
	public class DuckFestivalCircleProgressBar : MonoBehaviour
	{
		// Token: 0x060057DA RID: 22490 RVA: 0x0001CB96 File Offset: 0x0001AD96
		public void SetProgress(DuckFestivalProgressViewModel progress)
		{
		}

		// Token: 0x060057DB RID: 22491 RVA: 0x0001CB98 File Offset: 0x0001AD98
		public Tween PlayProgressAnimation(DuckFestivalProgressViewModel progress, float duration, AnimationCurve animationCurve)
		{
			return null;
		}

		// Token: 0x060057DC RID: 22492 RVA: 0x0001CB9B File Offset: 0x0001AD9B
		[Button]
		public void SetProgress(float ratio)
		{
		}

		// Token: 0x060057DD RID: 22493 RVA: 0x0001CB9D File Offset: 0x0001AD9D
		[Button]
		public Tween PlayProgressAnimation(float ratio, float duration, AnimationCurve animationCurve)
		{
			return null;
		}

		// Token: 0x0400323D RID: 12861
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x0400323E RID: 12862
		[SerializeField]
		private float _progressEmptyValue;

		// Token: 0x0400323F RID: 12863
		[SerializeField]
		private float _progressFillValue;
	}
}
