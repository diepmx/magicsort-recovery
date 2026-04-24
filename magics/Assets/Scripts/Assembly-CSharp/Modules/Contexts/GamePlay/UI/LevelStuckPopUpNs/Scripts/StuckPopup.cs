using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x02000316 RID: 790
	public class StuckPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06000E84 RID: 3716 RVA: 0x00005689 File Offset: 0x00003889
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0000568B File Offset: 0x0000388B
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0000568E File Offset: 0x0000388E
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x00005691 File Offset: 0x00003891
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040007E6 RID: 2022
		[SerializeField]
		private AStuckPopupVariant _currentVariant;

		// Token: 0x040007E7 RID: 2023
		[SerializeField]
		private List<PlayOnView> _playOnViews;

		// Token: 0x040007E8 RID: 2024
		[SerializeField]
		private PlayOnWithRewardedButton _playOnWithRewardedButton;

		// Token: 0x040007E9 RID: 2025
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
