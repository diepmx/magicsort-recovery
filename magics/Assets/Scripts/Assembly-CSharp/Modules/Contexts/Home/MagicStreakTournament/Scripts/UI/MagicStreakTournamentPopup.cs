using System;
using System.Threading.Tasks;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI
{
	// Token: 0x02000895 RID: 2197
	public class MagicStreakTournamentPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06004721 RID: 18209 RVA: 0x00017361 File Offset: 0x00015561
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004722 RID: 18210 RVA: 0x00017363 File Offset: 0x00015563
		[Button]
		private void ShowInProgressView(MagicStreakTournamentPopupStateType magicStreakTournamentPopupStateType)
		{
		}

		// Token: 0x06004723 RID: 18211 RVA: 0x00017365 File Offset: 0x00015565
		[Button]
		private void ShowResultView()
		{
		}

		// Token: 0x06004724 RID: 18212 RVA: 0x00017367 File Offset: 0x00015567
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004725 RID: 18213 RVA: 0x0001736A File Offset: 0x0001556A
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004726 RID: 18214 RVA: 0x0001736D File Offset: 0x0001556D
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040028B4 RID: 10420
		[SerializeField]
		private MagicStreakTournamentResultController _resultController;

		// Token: 0x040028B5 RID: 10421
		[SerializeField]
		private MagicStreakTournamentInProgressController _inProgressController;

		// Token: 0x040028B6 RID: 10422
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x040028B7 RID: 10423
		private MagicStreakTournamentPopupStateType _magicStreakTournamentPopupStateType;
	}
}
