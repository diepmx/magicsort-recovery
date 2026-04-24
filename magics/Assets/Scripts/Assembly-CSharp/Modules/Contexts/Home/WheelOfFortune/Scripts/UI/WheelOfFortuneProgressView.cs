using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004B5 RID: 1205
	public class WheelOfFortuneProgressView : MonoBehaviour
	{
		// Token: 0x06002279 RID: 8825 RVA: 0x0000BB4A File Offset: 0x00009D4A
		public void Initialize(WheelOfFortuneViewModel viewModel, float progressBarSize)
		{
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x0000BB4C File Offset: 0x00009D4C
		public Tween PlayTextIncrease(int current, int target, int max, float duration)
		{
			return null;
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x0000BB4F File Offset: 0x00009D4F
		public Tween MoveProgressView(float deltaMovement)
		{
			return null;
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x0000BB52 File Offset: 0x00009D52
		private bool ShouldShow(WheelOfFortuneViewModel viewModel)
		{
			return false;
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x0000BB55 File Offset: 0x00009D55
		private void SetPosition(float progressBarSize)
		{
		}

		// Token: 0x0400125B RID: 4699
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x0400125C RID: 4700
		[SerializeField]
		private WheelOfFortuneAnimationConfig _config;
	}
}
