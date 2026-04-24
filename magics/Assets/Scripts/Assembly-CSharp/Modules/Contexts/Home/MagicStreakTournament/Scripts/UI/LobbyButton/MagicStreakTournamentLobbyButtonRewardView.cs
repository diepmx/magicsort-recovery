using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.LobbyButton
{
	// Token: 0x020008A6 RID: 2214
	public class MagicStreakTournamentLobbyButtonRewardView : MonoBehaviour
	{
		// Token: 0x060047BE RID: 18366 RVA: 0x000176D7 File Offset: 0x000158D7
		private void Awake()
		{
		}

		// Token: 0x060047BF RID: 18367 RVA: 0x000176D9 File Offset: 0x000158D9
		public void ShowRewards(List<RewardModel> rewards, float initialPercentage, float lastRewardPercentage, Action onCompleteAction)
		{
		}

		// Token: 0x060047C0 RID: 18368 RVA: 0x000176DB File Offset: 0x000158DB
		private void ToggleFrontBar(bool isActive)
		{
		}

		// Token: 0x060047C1 RID: 18369 RVA: 0x000176DD File Offset: 0x000158DD
		private void ToggleBackBar(bool isActive)
		{
		}

		// Token: 0x060047C2 RID: 18370 RVA: 0x000176DF File Offset: 0x000158DF
		private void SetFrontBarZero()
		{
		}

		// Token: 0x060047C3 RID: 18371 RVA: 0x000176E1 File Offset: 0x000158E1
		private void SetBackBarZero()
		{
		}

		// Token: 0x060047C4 RID: 18372 RVA: 0x000176E3 File Offset: 0x000158E3
		private Tween OpenBackBar()
		{
			return null;
		}

		// Token: 0x060047C5 RID: 18373 RVA: 0x000176E6 File Offset: 0x000158E6
		private Tween CloseBackBar()
		{
			return null;
		}

		// Token: 0x060047C6 RID: 18374 RVA: 0x000176E9 File Offset: 0x000158E9
		private Tween MoveCurrencyView(CurrencyView currencyView, Vector3 position, float duration, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x060047C7 RID: 18375 RVA: 0x000176EC File Offset: 0x000158EC
		private void SetCurrencyViewPosition(CurrencyView currencyView, Vector3 position)
		{
		}

		// Token: 0x060047C8 RID: 18376 RVA: 0x000176EE File Offset: 0x000158EE
		private Tween FillFrontBar(float percentage)
		{
			return null;
		}

		// Token: 0x060047C9 RID: 18377 RVA: 0x000176F1 File Offset: 0x000158F1
		private Tween FillFrontBarLeftOverValue(float percentage)
		{
			return null;
		}

		// Token: 0x060047CA RID: 18378 RVA: 0x000176F4 File Offset: 0x000158F4
		private Tween CloseFrontBar()
		{
			return null;
		}

		// Token: 0x060047CB RID: 18379 RVA: 0x000176F7 File Offset: 0x000158F7
		private Tween ScaleOutCurrencyView(CurrencyView currencyView)
		{
			return null;
		}

		// Token: 0x060047CC RID: 18380 RVA: 0x000176FA File Offset: 0x000158FA
		private Tween ScaleInCurrencyView(CurrencyView currencyView)
		{
			return null;
		}

		// Token: 0x060047CD RID: 18381 RVA: 0x000176FD File Offset: 0x000158FD
		private void PlayParticle(Vector3 position)
		{
		}

		// Token: 0x060047CE RID: 18382 RVA: 0x000176FF File Offset: 0x000158FF
		private Tween PlayParticleDelayed(Vector3 position)
		{
			return null;
		}

		// Token: 0x060047CF RID: 18383 RVA: 0x00017702 File Offset: 0x00015902
		private void ResetFrontBarFillValue()
		{
		}

		// Token: 0x060047D0 RID: 18384 RVA: 0x00017704 File Offset: 0x00015904
		private void ResetBackBarFillValue()
		{
		}

		// Token: 0x060047D1 RID: 18385 RVA: 0x00017706 File Offset: 0x00015906
		private Sequence GenerateOrderedRewardSequence(List<RewardModel> rewards, float initialPercentage, float lastRewardPercentage, Action onCompleteAction)
		{
			return null;
		}

		// Token: 0x060047D2 RID: 18386 RVA: 0x00017709 File Offset: 0x00015909
		private CurrencyView GetCurrency(List<RewardModel> rewards, int index)
		{
			return null;
		}

		// Token: 0x060047D3 RID: 18387 RVA: 0x0001770C File Offset: 0x0001590C
		private void ReturnCurrencyViews()
		{
		}

		// Token: 0x060047D4 RID: 18388 RVA: 0x0001770E File Offset: 0x0001590E
		public void OnPlayButtonClicked()
		{
		}

		// Token: 0x060047D5 RID: 18389 RVA: 0x00017710 File Offset: 0x00015910
		private void OnDisable()
		{
		}

		// Token: 0x060047D6 RID: 18390 RVA: 0x00017712 File Offset: 0x00015912
		private void OnDestroy()
		{
		}

		// Token: 0x0400291C RID: 10524
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x0400291D RID: 10525
		[SerializeField]
		private MagicStreakTournamentLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x0400291E RID: 10526
		[SerializeField]
		private SpriteRenderer _backBar;

		// Token: 0x0400291F RID: 10527
		[SerializeField]
		private SpriteRenderer _frontBar;

		// Token: 0x04002920 RID: 10528
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x04002921 RID: 10529
		private readonly List<CurrencyView> _usingCurrencyViews;

		// Token: 0x04002922 RID: 10530
		private Sequence _sequence;

		// Token: 0x04002923 RID: 10531
		private CurrencyView _activeCurrencyView;
	}
}
