using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Blob;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.Utils;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009D3 RID: 2515
	public class JourneyUnlockPopup : APopup
	{
		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x0600551E RID: 21790 RVA: 0x0001BCB4 File Offset: 0x00019EB4
		private JourneyUnlockAnimationConfig Anim
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600551F RID: 21791 RVA: 0x0001BCB7 File Offset: 0x00019EB7
		public override void Show(PopUpArguments popupArguments)
		{
		}

		// Token: 0x06005520 RID: 21792 RVA: 0x0001BCB9 File Offset: 0x00019EB9
		private void PlayShowAnimation()
		{
		}

		// Token: 0x06005521 RID: 21793 RVA: 0x0001BCBB File Offset: 0x00019EBB
		private void OnClickContinue()
		{
		}

		// Token: 0x06005522 RID: 21794 RVA: 0x0001BCBD File Offset: 0x00019EBD
		private Sequence CardScale()
		{
			return null;
		}

		// Token: 0x06005523 RID: 21795 RVA: 0x0001BCC0 File Offset: 0x00019EC0
		private string GetLevelRangeString(int startLevel, int levelRange)
		{
			return null;
		}

		// Token: 0x06005524 RID: 21796 RVA: 0x0001BCC3 File Offset: 0x00019EC3
		private void OnDestroy()
		{
		}

		// Token: 0x040030DF RID: 12511
		[SerializeField]
		private JourneyUnlockAnimationConfig _animationConfig;

		// Token: 0x040030E0 RID: 12512
		[SerializeField]
		private SpriteRenderer _background;

		// Token: 0x040030E1 RID: 12513
		[SerializeField]
		private Button _continueButton;

		// Token: 0x040030E2 RID: 12514
		[SerializeField]
		private TextSequenceAnimator _perfectText;

		// Token: 0x040030E3 RID: 12515
		[SerializeField]
		private Transform _perfectTextRoot;

		// Token: 0x040030E4 RID: 12516
		[SerializeField]
		private Transform _cardRoot;

		// Token: 0x040030E5 RID: 12517
		[SerializeField]
		private Transform _posterParent;

		// Token: 0x040030E6 RID: 12518
		[SerializeField]
		private Transform _buttonRoot;

		// Token: 0x040030E7 RID: 12519
		[SerializeField]
		private ParticleSystem _particles;

		// Token: 0x040030E8 RID: 12520
		[SerializeField]
		private ParticleSystem _congratsParticles;

		// Token: 0x040030E9 RID: 12521
		[SerializeField]
		private ParticleSystem _sunParticle;

		// Token: 0x040030EA RID: 12522
		[SerializeField]
		private TextMeshPro _titleText;

		// Token: 0x040030EB RID: 12523
		[SerializeField]
		private TextMeshPro _levelText;

		// Token: 0x040030EC RID: 12524
		private string _posterId;

		// Token: 0x040030ED RID: 12525
		private bool _isContinueClicked;

		// Token: 0x040030EE RID: 12526
		private bool _autoSelectJourneyPoster;
	}
}
