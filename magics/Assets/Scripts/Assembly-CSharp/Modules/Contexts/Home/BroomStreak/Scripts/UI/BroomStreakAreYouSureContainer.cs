using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B05 RID: 2821
	public class BroomStreakAreYouSureContainer : AreYouSureContainer
	{
		// Token: 0x060060BB RID: 24763 RVA: 0x0001F906 File Offset: 0x0001DB06
		public override void Initialize()
		{
		}

		// Token: 0x060060BC RID: 24764 RVA: 0x0001F908 File Offset: 0x0001DB08
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x060060BD RID: 24765 RVA: 0x0001F90B File Offset: 0x0001DB0B
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x060060BE RID: 24766 RVA: 0x0001F90E File Offset: 0x0001DB0E
		private void SetStickerRankText()
		{
		}

		// Token: 0x060060BF RID: 24767 RVA: 0x0001F910 File Offset: 0x0001DB10
		public override void Hide()
		{
		}

		// Token: 0x040037E4 RID: 14308
		[SerializeField]
		private BroomStreakAreYouSureAnimation _broomStreakAreYouSureAnimation;

		// Token: 0x040037E5 RID: 14309
		[SerializeField]
		private TextMeshPro _totalRankText;

		// Token: 0x040037E6 RID: 14310
		private BroomStreakService _broomStreakService;
	}
}
