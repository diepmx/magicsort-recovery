using System;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B34 RID: 2868
	public class DailyProgressRewardStepView : MonoBehaviour
	{
		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x060062FA RID: 25338 RVA: 0x000203F9 File Offset: 0x0001E5F9
		// (set) Token: 0x060062FB RID: 25339 RVA: 0x00020401 File Offset: 0x0001E601
		public bool IsStartStep { get; private set; }

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x060062FC RID: 25340 RVA: 0x0002040A File Offset: 0x0001E60A
		// (set) Token: 0x060062FD RID: 25341 RVA: 0x00020412 File Offset: 0x0001E612
		public int StepDate { get; set; }

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x060062FE RID: 25342 RVA: 0x0002041B File Offset: 0x0001E61B
		// (set) Token: 0x060062FF RID: 25343 RVA: 0x00020423 File Offset: 0x0001E623
		public bool IsClaimed { get; private set; }

		// Token: 0x06006300 RID: 25344 RVA: 0x0002042C File Offset: 0x0001E62C
		public void SetRewardStepView(CurrencyView currencyView, int currentDate)
		{
		}

		// Token: 0x06006301 RID: 25345 RVA: 0x0002042E File Offset: 0x0001E62E
		public void ScaleCurrency(float scale)
		{
		}

		// Token: 0x06006302 RID: 25346 RVA: 0x00020430 File Offset: 0x0001E630
		public void SetDateText(string date)
		{
		}

		// Token: 0x06006303 RID: 25347 RVA: 0x00020432 File Offset: 0x0001E632
		public void SetClaimedView()
		{
		}

		// Token: 0x06006304 RID: 25348 RVA: 0x00020434 File Offset: 0x0001E634
		public void SetUnclaimedView()
		{
		}

		// Token: 0x06006305 RID: 25349 RVA: 0x00020436 File Offset: 0x0001E636
		private void PlayRewardParticle()
		{
		}

		// Token: 0x06006306 RID: 25350 RVA: 0x00020438 File Offset: 0x0001E638
		private void GreenTickPrepare()
		{
		}

		// Token: 0x06006307 RID: 25351 RVA: 0x0002043A File Offset: 0x0001E63A
		private Tween PlayRewardStep()
		{
			return null;
		}

		// Token: 0x06006308 RID: 25352 RVA: 0x0002043D File Offset: 0x0001E63D
		public Sequence UnlockStepSequence()
		{
			return null;
		}

		// Token: 0x06006309 RID: 25353 RVA: 0x00020440 File Offset: 0x0001E640
		private void SetSeparatorSprite(Sprite sprite)
		{
		}

		// Token: 0x0600630A RID: 25354 RVA: 0x00020442 File Offset: 0x0001E642
		public void Dispose()
		{
		}

		// Token: 0x0400391F RID: 14623
		[SerializeField]
		private Transform _rewardPosition;

		// Token: 0x04003920 RID: 14624
		[SerializeField]
		private SpriteRenderer _greenTickSprite;

		// Token: 0x04003921 RID: 14625
		[SerializeField]
		private SpriteRenderer _separator;

		// Token: 0x04003922 RID: 14626
		[SerializeField]
		private ParticleSystem _claimRewardParticle;

		// Token: 0x04003923 RID: 14627
		[SerializeField]
		private DailyAnimationConfig _animationConfig;

		// Token: 0x04003924 RID: 14628
		[SerializeField]
		private DailySpriteConfig _spriteConfig;

		// Token: 0x04003925 RID: 14629
		[SerializeField]
		private TextMeshPro _dateText;

		// Token: 0x04003929 RID: 14633
		private CurrencyView _currentCurrencyView;

		// Token: 0x0400392A RID: 14634
		private Sequence _unlockSequence;
	}
}
