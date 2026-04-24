using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts
{
	// Token: 0x020002EC RID: 748
	public class LevelWinCoinRewardView : MonoBehaviour
	{
		// Token: 0x06000DA9 RID: 3497 RVA: 0x0000539F File Offset: 0x0000359F
		public void SetCoinRewardAmount(int amount)
		{
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x000053A1 File Offset: 0x000035A1
		public void PlayAmount(int oldAmount, int amount)
		{
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x000053A3 File Offset: 0x000035A3
		public void PlayParticleAnimation()
		{
		}

		// Token: 0x040006A6 RID: 1702
		[SerializeField]
		private TextMeshPro _text;

		// Token: 0x040006A7 RID: 1703
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x040006A8 RID: 1704
		private Tween _amountChangeTween;
	}
}
