using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.Scaler;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007AC RID: 1964
	public class TreasureDrillStepElementView : BasicView
	{
		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06003E78 RID: 15992 RVA: 0x000148DB File Offset: 0x00012ADB
		// (set) Token: 0x06003E79 RID: 15993 RVA: 0x000148E3 File Offset: 0x00012AE3
		public override int Id { get; set; }

		// Token: 0x06003E7A RID: 15994 RVA: 0x000148EC File Offset: 0x00012AEC
		public override void Initialize()
		{
		}

		// Token: 0x06003E7B RID: 15995 RVA: 0x000148EE File Offset: 0x00012AEE
		public override void Recycle()
		{
		}

		// Token: 0x06003E7C RID: 15996 RVA: 0x000148F0 File Offset: 0x00012AF0
		public void SetModel(TreasureDrillStepViewModel viewModel)
		{
		}

		// Token: 0x06003E7D RID: 15997 RVA: 0x000148F2 File Offset: 0x00012AF2
		public int GetStepIndex()
		{
			return 0;
		}

		// Token: 0x06003E7E RID: 15998 RVA: 0x000148F5 File Offset: 0x00012AF5
		private void OnClaimButtonClick()
		{
		}

		// Token: 0x06003E7F RID: 15999 RVA: 0x000148F7 File Offset: 0x00012AF7
		public void OnClaimStep(TreasureDrillStepViewModel stepViewModel)
		{
		}

		// Token: 0x06003E80 RID: 16000 RVA: 0x000148F9 File Offset: 0x00012AF9
		public void OnUnlocked(TreasureDrillStepViewModel stepViewModel)
		{
		}

		// Token: 0x06003E81 RID: 16001 RVA: 0x000148FB File Offset: 0x00012AFB
		public void OnProgressbarAnimation(TreasureDrillStepViewModel stepViewModel)
		{
		}

		// Token: 0x06003E82 RID: 16002 RVA: 0x000148FD File Offset: 0x00012AFD
		private void SetReadyToClaim(TreasureDrillStepViewModel treasureDrillStepViewModel)
		{
		}

		// Token: 0x06003E83 RID: 16003 RVA: 0x000148FF File Offset: 0x00012AFF
		private void SetClaimed(TreasureDrillStepViewModel treasureDrillStepViewModel)
		{
		}

		// Token: 0x06003E84 RID: 16004 RVA: 0x00014901 File Offset: 0x00012B01
		private void SetInProgress(TreasureDrillStepViewModel treasureDrillStepViewModel)
		{
		}

		// Token: 0x06003E85 RID: 16005 RVA: 0x00014903 File Offset: 0x00012B03
		private void SetupViewBasedOnPurchaseState(bool isLocked)
		{
		}

		// Token: 0x06003E86 RID: 16006 RVA: 0x00014905 File Offset: 0x00012B05
		private void DeactivateAllUIElements()
		{
		}

		// Token: 0x06003E87 RID: 16007 RVA: 0x00014907 File Offset: 0x00012B07
		private void SetActiveUIReferences(bool isLocked)
		{
		}

		// Token: 0x06003E88 RID: 16008 RVA: 0x00014909 File Offset: 0x00012B09
		public bool ShouldPlayProgressBarAnimation()
		{
			return false;
		}

		// Token: 0x06003E89 RID: 16009 RVA: 0x0001490C File Offset: 0x00012B0C
		public Sequence PlayProgressBarAnimation(float duration)
		{
			return null;
		}

		// Token: 0x06003E8A RID: 16010 RVA: 0x0001490F File Offset: 0x00012B0F
		public bool ShouldPlayTaskCompleteAnimation()
		{
			return false;
		}

		// Token: 0x06003E8B RID: 16011 RVA: 0x00014912 File Offset: 0x00012B12
		public Sequence PlayTaskCompleteAnimation()
		{
			return null;
		}

		// Token: 0x06003E8C RID: 16012 RVA: 0x00014915 File Offset: 0x00012B15
		public Sequence PlayClaimAnimation()
		{
			return null;
		}

		// Token: 0x06003E8D RID: 16013 RVA: 0x00014918 File Offset: 0x00012B18
		private void PrepareClaimView()
		{
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x0001491A File Offset: 0x00012B1A
		private Sequence PlayTickAnimation()
		{
			return null;
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x0001491D File Offset: 0x00012B1D
		private Sequence PlayRewardRevealAnimation()
		{
			return null;
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x00014920 File Offset: 0x00012B20
		public Sequence PlayLockFallAnimation()
		{
			return null;
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x00014923 File Offset: 0x00012B23
		private void UpdateClaimButtonClickability()
		{
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x00014925 File Offset: 0x00012B25
		private void ShowClaimInfoTextOnNotPurchased()
		{
		}

		// Token: 0x040023AD RID: 9133
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x040023AE RID: 9134
		[SerializeField]
		private TreasureDrillSpriteConfig _spriteConfig;

		// Token: 0x040023AF RID: 9135
		[SerializeField]
		private SpriteRenderer _backgroundRenderer;

		// Token: 0x040023B0 RID: 9136
		[SerializeField]
		private Transform _claimButtonParent;

		// Token: 0x040023B1 RID: 9137
		[SerializeField]
		private Button _claimButton;

		// Token: 0x040023B2 RID: 9138
		[SerializeField]
		private TreasureDrillProgressBar _treasureDrillProgressBarPostPurchase;

		// Token: 0x040023B3 RID: 9139
		[SerializeField]
		private TextMeshPro _notCompletedInfoTextPostPurchase;

		// Token: 0x040023B4 RID: 9140
		[SerializeField]
		private TextMeshPro _claimedTextPostPurchase;

		// Token: 0x040023B5 RID: 9141
		[SerializeField]
		private TextMeshPro _completedInfoTextPostPurchase;

		// Token: 0x040023B6 RID: 9142
		[SerializeField]
		private Transform _tickContainerPostPurchase;

		// Token: 0x040023B7 RID: 9143
		[SerializeField]
		private ParticleSystem _tickParticlePostPurchase;

		// Token: 0x040023B8 RID: 9144
		[SerializeField]
		private TreasureDrillProgressBar _treasureDrillProgressBarPrePurchase;

		// Token: 0x040023B9 RID: 9145
		[SerializeField]
		private TextMeshPro _notCompletedInfoTextPrePurchase;

		// Token: 0x040023BA RID: 9146
		[SerializeField]
		private TextMeshPro _completedInfoTextPrePurchase;

		// Token: 0x040023BB RID: 9147
		[SerializeField]
		private TextMeshPro _claimedTextPrePurchase;

		// Token: 0x040023BC RID: 9148
		[SerializeField]
		private Transform _tickContainerPrePurchaser;

		// Token: 0x040023BD RID: 9149
		[SerializeField]
		private ParticleSystem _tickParticlePrePurchase;

		// Token: 0x040023BE RID: 9150
		[SerializeField]
		private Transform _taskContainerBeforeBuy;

		// Token: 0x040023BF RID: 9151
		[SerializeField]
		private Transform _taskContainerAfterBuy;

		// Token: 0x040023C0 RID: 9152
		[SerializeField]
		private TreasureDrillPopUpConfig _treasureDrillPopUpConfig;

		// Token: 0x040023C1 RID: 9153
		[SerializeField]
		private TreasureDrillAnimationConfig _animationConfig;

		// Token: 0x040023C2 RID: 9154
		[SerializeField]
		private TreasureDrillLockAnimationView _lockAnimationView;

		// Token: 0x040023C3 RID: 9155
		[SerializeField]
		private TreasureDrillRewardContainer _rewardContainer;

		// Token: 0x040023C4 RID: 9156
		[SerializeField]
		private ToolbarButton _toolbarButton;

		// Token: 0x040023C5 RID: 9157
		[SerializeField]
		private Button _claimInfoTextButton;

		// Token: 0x040023C6 RID: 9158
		[SerializeField]
		private UIElementScaler _scaler;

		// Token: 0x040023C8 RID: 9160
		private TreasureDrillProgressBar _treasureDrillProgressBar;

		// Token: 0x040023C9 RID: 9161
		private TextMeshPro _notCompletedInfoText;

		// Token: 0x040023CA RID: 9162
		private TextMeshPro _claimedText;

		// Token: 0x040023CB RID: 9163
		private TextMeshPro _completedInfoText;

		// Token: 0x040023CC RID: 9164
		private Transform _tickContainer;

		// Token: 0x040023CD RID: 9165
		private ParticleSystem _tickParticle;

		// Token: 0x040023CE RID: 9166
		private TreasureDrillStepViewModel _stepViewModel;

		// Token: 0x040023CF RID: 9167
		private bool _isReadyToClaim;

		// Token: 0x040023D0 RID: 9168
		private bool _lockShakeAnimationIsPlaying;

		// Token: 0x040023D1 RID: 9169
		private Sequence _lockShakeSequence;
	}
}
