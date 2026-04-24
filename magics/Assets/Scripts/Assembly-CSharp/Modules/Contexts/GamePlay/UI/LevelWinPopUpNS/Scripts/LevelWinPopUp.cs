using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.BroomStreak.Scripts.UI;
using Modules.Contexts.Home.JetpackRace.Scripts.UI;
using Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI;
using Modules.Contexts.Home.MagicStreakGAE.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;
using UnityEngine.Serialization;

namespace Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts
{
	// Token: 0x020002F0 RID: 752
	public class LevelWinPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x000053E3 File Offset: 0x000035E3
		private bool IsDaily
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x000053E6 File Offset: 0x000035E6
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x000053E8 File Offset: 0x000035E8
		private bool ShouldShow2XRewarded()
		{
			return false;
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x000053EB File Offset: 0x000035EB
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x000053EE File Offset: 0x000035EE
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x000053F1 File Offset: 0x000035F1
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040006C0 RID: 1728
		[SerializeField]
		private MagicStreakTournamentBannerView _magicStreakTournamentBannerView;

		// Token: 0x040006C1 RID: 1729
		[SerializeField]
		[FormerlySerializedAs("_magicStreakGaeLevelWinBannerView")]
		private MagicStreakGaeBannerView _magicStreakGaeBannerView;

		// Token: 0x040006C2 RID: 1730
		[SerializeField]
		private TowerWinStreakBannerView _towerWinStreakBannerView;

		// Token: 0x040006C3 RID: 1731
		[SerializeField]
		private BroomStreakBannerView _broomStreakBannerView;

		// Token: 0x040006C4 RID: 1732
		[SerializeField]
		private JetpackRaceBannerView _jetpackRaceBannerView;

		// Token: 0x040006C5 RID: 1733
		[SerializeField]
		private JetpackRaceWithStageBannerView _jetpackRaceWithStageBannerView;

		// Token: 0x040006C6 RID: 1734
		[SerializeField]
		private LevelWinContinueOrQuitButton _continueButton;

		// Token: 0x040006C7 RID: 1735
		[SerializeField]
		private LevelWinPopUpView _levelWinPopUpViewWithout2x;

		// Token: 0x040006C8 RID: 1736
		[SerializeField]
		private LevelWinPopUpView _levelWinPopUpViewWith2x;

		// Token: 0x040006C9 RID: 1737
		private LevelWinPopUpView _levelWinPopUpView;

		// Token: 0x040006CA RID: 1738
		private LevelWinPopUpArguments _levelWinPopUpArguments;

		// Token: 0x040006CB RID: 1739
		private bool _isHardLevel;

		// Token: 0x040006CC RID: 1740
		private bool _isSuperHardLevel;
	}
}
