using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009C5 RID: 2501
	public class JetpackRaceInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06005494 RID: 21652 RVA: 0x0001BA9F File Offset: 0x00019C9F
		private void OnDestroy()
		{
		}

		// Token: 0x06005495 RID: 21653 RVA: 0x0001BAA1 File Offset: 0x00019CA1
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06005496 RID: 21654 RVA: 0x0001BAA3 File Offset: 0x00019CA3
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06005497 RID: 21655 RVA: 0x0001BAA5 File Offset: 0x00019CA5
		private void SubscribeButton()
		{
		}

		// Token: 0x06005498 RID: 21656 RVA: 0x0001BAA7 File Offset: 0x00019CA7
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06005499 RID: 21657 RVA: 0x0001BAA9 File Offset: 0x00019CA9
		private void ClosePopup()
		{
		}

		// Token: 0x0600549A RID: 21658 RVA: 0x0001BAAB File Offset: 0x00019CAB
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600549B RID: 21659 RVA: 0x0001BAAD File Offset: 0x00019CAD
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600549C RID: 21660 RVA: 0x0001BAB0 File Offset: 0x00019CB0
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600549D RID: 21661 RVA: 0x0001BAB3 File Offset: 0x00019CB3
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0600549E RID: 21662 RVA: 0x0001BAB6 File Offset: 0x00019CB6
		public void SetInfoTextLevelCount()
		{
		}

		// Token: 0x04003083 RID: 12419
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04003084 RID: 12420
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04003085 RID: 12421
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04003086 RID: 12422
		[SerializeField]
		private TextMeshPro _infoText1;

		// Token: 0x04003087 RID: 12423
		[SerializeField]
		private TextMeshPro _infoText2;

		// Token: 0x04003088 RID: 12424
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04003089 RID: 12425
		private Sequence _sequence;
	}
}
