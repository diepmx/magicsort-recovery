using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B38 RID: 2872
	public class DailyStuckPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06006327 RID: 25383 RVA: 0x000204FF File Offset: 0x0001E6FF
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06006328 RID: 25384 RVA: 0x00020501 File Offset: 0x0001E701
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06006329 RID: 25385 RVA: 0x00020504 File Offset: 0x0001E704
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600632A RID: 25386 RVA: 0x00020507 File Offset: 0x0001E707
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04003939 RID: 14649
		[SerializeField]
		private PlayOnView _playOnView;

		// Token: 0x0400393A RID: 14650
		[SerializeField]
		private ADailyStuckPopUpVariant _currentVariant;

		// Token: 0x0400393B RID: 14651
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
