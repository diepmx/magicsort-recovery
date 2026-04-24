using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner
{
	// Token: 0x020008B3 RID: 2227
	public class MagicStreakAreYouSureView : AreYouSureContainer
	{
		// Token: 0x06004847 RID: 18503 RVA: 0x000178E8 File Offset: 0x00015AE8
		public override void Initialize()
		{
		}

		// Token: 0x06004848 RID: 18504 RVA: 0x000178EA File Offset: 0x00015AEA
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06004849 RID: 18505 RVA: 0x000178ED File Offset: 0x00015AED
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x0600484A RID: 18506 RVA: 0x000178F0 File Offset: 0x00015AF0
		public override void Hide()
		{
		}

		// Token: 0x0400296E RID: 10606
		[SerializeField]
		private MagicStreakTournamentProgressAnimationView _magicStreakProgressAnimationView;

		// Token: 0x0400296F RID: 10607
		private MagicStreakService _magicStreakService;
	}
}
