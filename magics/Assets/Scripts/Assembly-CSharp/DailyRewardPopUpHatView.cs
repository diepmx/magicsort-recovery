using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

// Token: 0x0200000A RID: 10
public class DailyRewardPopUpHatView : MonoBehaviour
{
	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600001A RID: 26 RVA: 0x00002135 File Offset: 0x00000335
	// (set) Token: 0x0600001B RID: 27 RVA: 0x0000213D File Offset: 0x0000033D
	public RewardModel RevealedReward { get; private set; }

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600001C RID: 28 RVA: 0x00002146 File Offset: 0x00000346
	// (set) Token: 0x0600001D RID: 29 RVA: 0x0000214E File Offset: 0x0000034E
	public CurrencyView RevealedRewardCurrencyView { get; private set; }

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x0600001E RID: 30 RVA: 0x00002157 File Offset: 0x00000357
	public Button Button
	{
		get
		{
			return null;
		}
	}

	// Token: 0x0600001F RID: 31 RVA: 0x0000215A File Offset: 0x0000035A
	public void PlayOpenAnimation(bool darkenRewards = false)
	{
	}

	// Token: 0x06000020 RID: 32 RVA: 0x0000215C File Offset: 0x0000035C
	public void PlayOpenAnimationWithoutDarkening()
	{
	}

	// Token: 0x06000021 RID: 33 RVA: 0x0000215E File Offset: 0x0000035E
	public void DarkenHatViews()
	{
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00002160 File Offset: 0x00000360
	public float GetClipLength()
	{
		return 0f;
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00002167 File Offset: 0x00000367
	public void OpenImmediate()
	{
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00002169 File Offset: 0x00000369
	public void RevealReward(RewardModel reward, bool isParticleActive)
	{
	}

	// Token: 0x06000025 RID: 37 RVA: 0x0000216B File Offset: 0x0000036B
	public Transform GetRewardParent()
	{
		return null;
	}

	// Token: 0x0400001D RID: 29
	[SerializeField]
	private Button _button;

	// Token: 0x0400001E RID: 30
	[SerializeField]
	private Transform _rewardParent;

	// Token: 0x0400001F RID: 31
	[SerializeField]
	private CurrencyViewFactory _currencyViewFactory;

	// Token: 0x04000020 RID: 32
	[SerializeField]
	private Animation _animation;

	// Token: 0x04000021 RID: 33
	[SerializeField]
	private AnimationClip _openAnimationClip;

	// Token: 0x04000022 RID: 34
	[SerializeField]
	private AnimationClip _openAnimationWithoutDarkeningClip;

	// Token: 0x04000023 RID: 35
	[SerializeField]
	private AnimationClip _openImmediateAnimationClip;

	// Token: 0x04000024 RID: 36
	[SerializeField]
	private GameObject _unlockParticle;

	// Token: 0x04000027 RID: 39
	[SerializeField]
	private List<SpriteRenderer> _hatSpriteRenderers;
}
