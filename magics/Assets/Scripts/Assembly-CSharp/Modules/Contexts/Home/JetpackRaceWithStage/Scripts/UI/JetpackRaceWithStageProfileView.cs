using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x0200099F RID: 2463
	public class JetpackRaceWithStageProfileView : MonoBehaviour
	{
		// Token: 0x060052B8 RID: 21176 RVA: 0x0001AFE5 File Offset: 0x000191E5
		public void Initialize(JetpackRaceWithStageLeaderboardPlayerViewModel viewModel, Vector3 position)
		{
		}

		// Token: 0x060052B9 RID: 21177 RVA: 0x0001AFE7 File Offset: 0x000191E7
		public void Dispose()
		{
		}

		// Token: 0x060052BA RID: 21178 RVA: 0x0001AFE9 File Offset: 0x000191E9
		public void Show()
		{
		}

		// Token: 0x060052BB RID: 21179 RVA: 0x0001AFEB File Offset: 0x000191EB
		public void Hide()
		{
		}

		// Token: 0x04002F8C RID: 12172
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04002F8D RID: 12173
		[SerializeField]
		private Sprite _userBackground;

		// Token: 0x04002F8E RID: 12174
		[SerializeField]
		private Sprite _opponentBackground;

		// Token: 0x04002F8F RID: 12175
		[SerializeField]
		private SpriteRenderer _backgroundRenderer;

		// Token: 0x04002F90 RID: 12176
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x04002F91 RID: 12177
		[SerializeField]
		private ProfileNameStyleView _profileNameStyleView;
	}
}
