using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x02000949 RID: 2377
	public class MagicBottleInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004F77 RID: 20343 RVA: 0x00019F1A File Offset: 0x0001811A
		private void OnDestroy()
		{
		}

		// Token: 0x06004F78 RID: 20344 RVA: 0x00019F1C File Offset: 0x0001811C
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06004F79 RID: 20345 RVA: 0x00019F1E File Offset: 0x0001811E
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06004F7A RID: 20346 RVA: 0x00019F20 File Offset: 0x00018120
		private void SubscribeButton()
		{
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x00019F22 File Offset: 0x00018122
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x00019F24 File Offset: 0x00018124
		private void ClosePopup()
		{
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x00019F26 File Offset: 0x00018126
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004F7E RID: 20350 RVA: 0x00019F28 File Offset: 0x00018128
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004F7F RID: 20351 RVA: 0x00019F2B File Offset: 0x0001812B
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x00019F2E File Offset: 0x0001812E
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002DAC RID: 11692
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04002DAD RID: 11693
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04002DAE RID: 11694
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04002DAF RID: 11695
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002DB0 RID: 11696
		private Sequence _sequence;

		// Token: 0x04002DB1 RID: 11697
		[SerializeField]
		private TextMeshPro _neededLevelText;
	}
}
