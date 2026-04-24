using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008FE RID: 2302
	public class MagicPassInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004C3E RID: 19518 RVA: 0x00018EB0 File Offset: 0x000170B0
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004C3F RID: 19519 RVA: 0x00018EB2 File Offset: 0x000170B2
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004C40 RID: 19520 RVA: 0x00018EB5 File Offset: 0x000170B5
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06004C41 RID: 19521 RVA: 0x00018EB7 File Offset: 0x000170B7
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06004C42 RID: 19522 RVA: 0x00018EB9 File Offset: 0x000170B9
		private void SubscribeButton()
		{
		}

		// Token: 0x06004C43 RID: 19523 RVA: 0x00018EBB File Offset: 0x000170BB
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06004C44 RID: 19524 RVA: 0x00018EBD File Offset: 0x000170BD
		private void ClosePopup()
		{
		}

		// Token: 0x06004C45 RID: 19525 RVA: 0x00018EBF File Offset: 0x000170BF
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004C46 RID: 19526 RVA: 0x00018EC2 File Offset: 0x000170C2
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06004C47 RID: 19527 RVA: 0x00018EC5 File Offset: 0x000170C5
		private void OnDestroy()
		{
		}

		// Token: 0x04002BBB RID: 11195
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04002BBC RID: 11196
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04002BBD RID: 11197
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04002BBE RID: 11198
		[SerializeField]
		private TextMeshPro _normalLevelKeyCountText;

		// Token: 0x04002BBF RID: 11199
		[SerializeField]
		private TextMeshPro _hardLevelKeyCountText;

		// Token: 0x04002BC0 RID: 11200
		[SerializeField]
		private TextMeshPro _superHardLevelKeyCountText;

		// Token: 0x04002BC1 RID: 11201
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04002BC2 RID: 11202
		private MagicPassViewModel _viewModel;

		// Token: 0x04002BC3 RID: 11203
		private bool _isForceOpened;

		// Token: 0x04002BC4 RID: 11204
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002BC5 RID: 11205
		private Sequence _sequence;
	}
}
