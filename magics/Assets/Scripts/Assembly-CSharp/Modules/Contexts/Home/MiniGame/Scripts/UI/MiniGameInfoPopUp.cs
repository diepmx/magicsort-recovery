using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x0200084D RID: 2125
	public class MiniGameInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004488 RID: 17544 RVA: 0x000168C5 File Offset: 0x00014AC5
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004489 RID: 17545 RVA: 0x000168C7 File Offset: 0x00014AC7
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600448A RID: 17546 RVA: 0x000168CA File Offset: 0x00014ACA
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x0600448B RID: 17547 RVA: 0x000168CC File Offset: 0x00014ACC
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x0600448C RID: 17548 RVA: 0x000168CE File Offset: 0x00014ACE
		private void SubscribeButton()
		{
		}

		// Token: 0x0600448D RID: 17549 RVA: 0x000168D0 File Offset: 0x00014AD0
		private void UnsubscribeButton()
		{
		}

		// Token: 0x0600448E RID: 17550 RVA: 0x000168D2 File Offset: 0x00014AD2
		private void ClosePopup()
		{
		}

		// Token: 0x0600448F RID: 17551 RVA: 0x000168D4 File Offset: 0x00014AD4
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004490 RID: 17552 RVA: 0x000168D7 File Offset: 0x00014AD7
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06004491 RID: 17553 RVA: 0x000168DA File Offset: 0x00014ADA
		private void OnDestroy()
		{
		}

		// Token: 0x0400271B RID: 10011
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x0400271C RID: 10012
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x0400271D RID: 10013
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400271E RID: 10014
		[SerializeField]
		private TextMeshPro _normalLevelTridentCountText;

		// Token: 0x0400271F RID: 10015
		[SerializeField]
		private TextMeshPro _hardLevelTridentCountText;

		// Token: 0x04002720 RID: 10016
		[SerializeField]
		private TextMeshPro _superHardLevelTridentCountText;

		// Token: 0x04002721 RID: 10017
		[SerializeField]
		private TextMeshPro _firstTryInfoText;

		// Token: 0x04002722 RID: 10018
		[SerializeField]
		private Transform _firstTryInfoParent;

		// Token: 0x04002723 RID: 10019
		private MiniGameViewModel _viewModel;

		// Token: 0x04002724 RID: 10020
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002725 RID: 10021
		private Sequence _sequence;

		// Token: 0x04002726 RID: 10022
		private const string first_try_localization_term = "MiniGameTridentInfoStep4";
	}
}
