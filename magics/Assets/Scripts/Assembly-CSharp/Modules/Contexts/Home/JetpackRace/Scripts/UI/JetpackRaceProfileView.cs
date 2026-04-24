using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009CE RID: 2510
	public class JetpackRaceProfileView : MonoBehaviour
	{
		// Token: 0x060054E9 RID: 21737 RVA: 0x0001BC0D File Offset: 0x00019E0D
		public void Initialize(JetpackRaceLeaderboardPlayerViewModel viewModel)
		{
		}

		// Token: 0x060054EA RID: 21738 RVA: 0x0001BC0F File Offset: 0x00019E0F
		public void Dispose()
		{
		}

		// Token: 0x060054EB RID: 21739 RVA: 0x0001BC11 File Offset: 0x00019E11
		public void Show()
		{
		}

		// Token: 0x060054EC RID: 21740 RVA: 0x0001BC13 File Offset: 0x00019E13
		public void Hide()
		{
		}

		// Token: 0x040030B6 RID: 12470
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x040030B7 RID: 12471
		[SerializeField]
		private Sprite _userBackground;

		// Token: 0x040030B8 RID: 12472
		[SerializeField]
		private Sprite _opponentBackground;

		// Token: 0x040030B9 RID: 12473
		[SerializeField]
		private SpriteRenderer _backgroundRenderer;

		// Token: 0x040030BA RID: 12474
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x040030BB RID: 12475
		[SerializeField]
		private ProfileNameStyleView _profileNameStyleView;
	}
}
