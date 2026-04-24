using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000ACD RID: 2765
	public class ChampionsLeaguePreJoinPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06005D8C RID: 23948 RVA: 0x0001E6F5 File Offset: 0x0001C8F5
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005D8D RID: 23949 RVA: 0x0001E6F7 File Offset: 0x0001C8F7
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005D8E RID: 23950 RVA: 0x0001E6FA File Offset: 0x0001C8FA
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005D8F RID: 23951 RVA: 0x0001E6FD File Offset: 0x0001C8FD
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06005D90 RID: 23952 RVA: 0x0001E700 File Offset: 0x0001C900
		private void ActivateEloItems(int elo)
		{
		}

		// Token: 0x04003672 RID: 13938
		[SerializeField]
		private List<ChampionsLeaguePreJoinPopup.EloItems> _eloItems;

		// Token: 0x04003673 RID: 13939
		[SerializeField]
		private Timer _timer;

		// Token: 0x04003674 RID: 13940
		[SerializeField]
		private ChampionsLeaguePreJoinProgressBarController _championsLeaguePreJoinProgressBarController;

		// Token: 0x04003675 RID: 13941
		[SerializeField]
		private TextMeshPro _descriptionText;

		// Token: 0x04003676 RID: 13942
		[SerializeField]
		private Animation _heroImageAnimation;

		// Token: 0x04003677 RID: 13943
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x02001193 RID: 4499
		[Serializable]
		public class EloItems
		{
			// Token: 0x0400514D RID: 20813
			public int Elo;

			// Token: 0x0400514E RID: 20814
			public List<GameObject> Items;
		}
	}
}
