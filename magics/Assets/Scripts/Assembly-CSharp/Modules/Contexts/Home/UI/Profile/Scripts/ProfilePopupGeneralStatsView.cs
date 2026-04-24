using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000731 RID: 1841
	public class ProfilePopupGeneralStatsView : MonoBehaviour
	{
		// Token: 0x060039CD RID: 14797 RVA: 0x00013198 File Offset: 0x00011398
		private void OnEnable()
		{
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x0001319A File Offset: 0x0001139A
		private void UpdateWinCountText(TextMeshPro text, int winCount)
		{
		}

		// Token: 0x040020FB RID: 8443
		[SerializeField]
		private TextMeshPro _firstTryWinCountText;

		// Token: 0x040020FC RID: 8444
		[SerializeField]
		private TextMeshPro _streakTournamentWinCountText;

		// Token: 0x040020FD RID: 8445
		[SerializeField]
		private TextMeshPro _weeklyWinCountText;

		// Token: 0x040020FE RID: 8446
		[SerializeField]
		private TextMeshPro _broomStreakMaxStreakText;

		// Token: 0x040020FF RID: 8447
		[SerializeField]
		private TextMeshPro _jetpackRaceWinCountText;

		// Token: 0x04002100 RID: 8448
		[SerializeField]
		private TextMeshPro _skyJumpWinCountText;

		// Token: 0x04002101 RID: 8449
		[SerializeField]
		private TextMeshPro _bronzeWinCountText;

		// Token: 0x04002102 RID: 8450
		[SerializeField]
		private TextMeshPro _silverWinCountText;

		// Token: 0x04002103 RID: 8451
		[SerializeField]
		private TextMeshPro _goldWinCountText;

		// Token: 0x04002104 RID: 8452
		[SerializeField]
		private TextMeshPro _emeraldWinCountText;

		// Token: 0x04002105 RID: 8453
		[SerializeField]
		private TextMeshPro _diamondWinCountText;
	}
}
