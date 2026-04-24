using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x0200079F RID: 1951
	public class TreasureDrillInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06003E16 RID: 15894 RVA: 0x00014747 File Offset: 0x00012947
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06003E17 RID: 15895 RVA: 0x00014749 File Offset: 0x00012949
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06003E18 RID: 15896 RVA: 0x0001474B File Offset: 0x0001294B
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06003E19 RID: 15897 RVA: 0x0001474D File Offset: 0x0001294D
		private void OnDestroy()
		{
		}

		// Token: 0x06003E1A RID: 15898 RVA: 0x0001474F File Offset: 0x0001294F
		private void SubscribeButton()
		{
		}

		// Token: 0x06003E1B RID: 15899 RVA: 0x00014751 File Offset: 0x00012951
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06003E1C RID: 15900 RVA: 0x00014753 File Offset: 0x00012953
		private void ClosePopup()
		{
		}

		// Token: 0x06003E1D RID: 15901 RVA: 0x00014755 File Offset: 0x00012955
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003E1E RID: 15902 RVA: 0x00014758 File Offset: 0x00012958
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003E1F RID: 15903 RVA: 0x0001475B File Offset: 0x0001295B
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002362 RID: 9058
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04002363 RID: 9059
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04002364 RID: 9060
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04002365 RID: 9061
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002366 RID: 9062
		private Sequence _sequence;
	}
}
