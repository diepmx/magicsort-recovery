using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x02000930 RID: 2352
	public class MagicLabInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06004E64 RID: 20068 RVA: 0x0001994D File Offset: 0x00017B4D
		private void OnDestroy()
		{
		}

		// Token: 0x06004E65 RID: 20069 RVA: 0x0001994F File Offset: 0x00017B4F
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06004E66 RID: 20070 RVA: 0x00019951 File Offset: 0x00017B51
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06004E67 RID: 20071 RVA: 0x00019953 File Offset: 0x00017B53
		private void SubscribeButton()
		{
		}

		// Token: 0x06004E68 RID: 20072 RVA: 0x00019955 File Offset: 0x00017B55
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06004E69 RID: 20073 RVA: 0x00019957 File Offset: 0x00017B57
		private void ClosePopup()
		{
		}

		// Token: 0x06004E6A RID: 20074 RVA: 0x00019959 File Offset: 0x00017B59
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004E6B RID: 20075 RVA: 0x0001995B File Offset: 0x00017B5B
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004E6C RID: 20076 RVA: 0x0001995E File Offset: 0x00017B5E
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004E6D RID: 20077 RVA: 0x00019961 File Offset: 0x00017B61
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002D18 RID: 11544
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04002D19 RID: 11545
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04002D1A RID: 11546
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04002D1B RID: 11547
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002D1C RID: 11548
		private Sequence _sequence;
	}
}
