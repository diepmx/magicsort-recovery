using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x0200065C RID: 1628
	public class SnitchActivationPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060030CA RID: 12490 RVA: 0x00010116 File Offset: 0x0000E316
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x00010118 File Offset: 0x0000E318
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x0001011A File Offset: 0x0000E31A
		private void SubscribeButton()
		{
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x0001011C File Offset: 0x0000E31C
		private void UnsubscribeButton()
		{
		}

		// Token: 0x060030CE RID: 12494 RVA: 0x0001011E File Offset: 0x0000E31E
		private void ClosePopup()
		{
		}

		// Token: 0x060030CF RID: 12495 RVA: 0x00010120 File Offset: 0x0000E320
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x060030D0 RID: 12496 RVA: 0x00010122 File Offset: 0x0000E322
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060030D1 RID: 12497 RVA: 0x00010125 File Offset: 0x0000E325
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x00010128 File Offset: 0x0000E328
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x0001012B File Offset: 0x0000E32B
		private void OnDestroy()
		{
		}

		// Token: 0x04001BA9 RID: 7081
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04001BAA RID: 7082
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04001BAB RID: 7083
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04001BAC RID: 7084
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001BAD RID: 7085
		private Sequence _sequence;
	}
}
