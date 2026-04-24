using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AD3 RID: 2771
	public class ChampionsLeaguePromotionPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06005DA9 RID: 23977 RVA: 0x0001E761 File Offset: 0x0001C961
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005DAA RID: 23978 RVA: 0x0001E763 File Offset: 0x0001C963
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005DAB RID: 23979 RVA: 0x0001E766 File Offset: 0x0001C966
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005DAC RID: 23980 RVA: 0x0001E769 File Offset: 0x0001C969
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040036A2 RID: 13986
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x040036A3 RID: 13987
		[SerializeField]
		private ChampionsLeaguePromotionAnimationHandler _animationHandler;
	}
}
