using System;
using DG.Tweening;
using Modules.Contexts.Home.ChampionsLeague.UI;
using Modules.Contexts.Home.Journey.Scripts.UI;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x020006F8 RID: 1784
	public class HomeController : MonoBehaviour
	{
		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06003823 RID: 14371 RVA: 0x00012A02 File Offset: 0x00010C02
		public PlayButtonContainer PlayButton
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x00012A05 File Offset: 0x00010C05
		public void Initialize()
		{
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x00012A07 File Offset: 0x00010C07
		public void Dispose()
		{
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x00012A09 File Offset: 0x00010C09
		private void ChampionsLeaguePosterSelectionUpdated(bool isSelected)
		{
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x00012A0B File Offset: 0x00010C0B
		private void UpdateHomeBackground()
		{
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x00012A0D File Offset: 0x00010C0D
		public Sequence HideUI()
		{
			return null;
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x00012A10 File Offset: 0x00010C10
		public Sequence ShowUI()
		{
			return null;
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x00012A13 File Offset: 0x00010C13
		public void PrepareHomeUi(int level)
		{
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x00012A15 File Offset: 0x00010C15
		public Sequence PlayLevelTextChangeAnimations()
		{
			return null;
		}

		// Token: 0x04001FA4 RID: 8100
		[SerializeField]
		private PlayButtonContainer _playButton;

		// Token: 0x04001FA5 RID: 8101
		[SerializeField]
		private JourneyHomePosterHandler _journeyHomePosterHandler;

		// Token: 0x04001FA6 RID: 8102
		[SerializeField]
		private ChampionsLeaguePosterHandler _championsLeaguePosterHandler;

		// Token: 0x04001FA7 RID: 8103
		[SerializeField]
		private Transform _topUi;

		// Token: 0x04001FA8 RID: 8104
		[SerializeField]
		private Transform _iconsLeft;

		// Token: 0x04001FA9 RID: 8105
		[SerializeField]
		private Transform _iconsRight;

		// Token: 0x04001FAA RID: 8106
		[SerializeField]
		private Transform _playButtonRoot;

		// Token: 0x04001FAB RID: 8107
		[SerializeField]
		private Transform _magicStreakGae;

		// Token: 0x04001FAC RID: 8108
		private HomeAnimationsConfig _homeAnimationsConfig;

		// Token: 0x04001FAD RID: 8109
		private Vector3 _topUiInitialPosition;

		// Token: 0x04001FAE RID: 8110
		private Vector3 _iconsLeftInitialPosition;

		// Token: 0x04001FAF RID: 8111
		private Vector3 _iconsRightInitialPosition;

		// Token: 0x04001FB0 RID: 8112
		private Vector3 _magicStreakGaeProgressbarInitialPosition;

		// Token: 0x04001FB1 RID: 8113
		private Vector3 _playButtonRootInitialPosition;
	}
}
