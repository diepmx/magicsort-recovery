using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008C1 RID: 2241
	public class MagicStreakGaeAreYouSureContainer : AreYouSureContainer
	{
		// Token: 0x06004942 RID: 18754 RVA: 0x00017F84 File Offset: 0x00016184
		public override void Initialize()
		{
		}

		// Token: 0x06004943 RID: 18755 RVA: 0x00017F86 File Offset: 0x00016186
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06004944 RID: 18756 RVA: 0x00017F89 File Offset: 0x00016189
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x06004945 RID: 18757 RVA: 0x00017F8C File Offset: 0x0001618C
		public override void Hide()
		{
		}

		// Token: 0x04002A16 RID: 10774
		[SerializeField]
		private MagicStreakTournamentProgressAnimationView _magicStreakProgressAnimationView;

		// Token: 0x04002A17 RID: 10775
		private MagicStreakGaeService _magicStreakGaeService;
	}
}
