using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008C9 RID: 2249
	public class MagicStreakGaeInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060049BA RID: 18874 RVA: 0x00018200 File Offset: 0x00016400
		private void OnDestroy()
		{
		}

		// Token: 0x060049BB RID: 18875 RVA: 0x00018202 File Offset: 0x00016402
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x060049BC RID: 18876 RVA: 0x00018204 File Offset: 0x00016404
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x060049BD RID: 18877 RVA: 0x00018206 File Offset: 0x00016406
		private void SubscribeButton()
		{
		}

		// Token: 0x060049BE RID: 18878 RVA: 0x00018208 File Offset: 0x00016408
		private void UnsubscribeButton()
		{
		}

		// Token: 0x060049BF RID: 18879 RVA: 0x0001820A File Offset: 0x0001640A
		private void ClosePopup()
		{
		}

		// Token: 0x060049C0 RID: 18880 RVA: 0x0001820C File Offset: 0x0001640C
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060049C1 RID: 18881 RVA: 0x0001820E File Offset: 0x0001640E
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060049C2 RID: 18882 RVA: 0x00018211 File Offset: 0x00016411
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060049C3 RID: 18883 RVA: 0x00018214 File Offset: 0x00016414
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002A4D RID: 10829
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04002A4E RID: 10830
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04002A4F RID: 10831
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04002A50 RID: 10832
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002A51 RID: 10833
		private Sequence _sequence;
	}
}
