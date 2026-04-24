using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x0200090C RID: 2316
	public class MagicPassVaultRewardPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004CE1 RID: 19681 RVA: 0x000190C7 File Offset: 0x000172C7
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004CE2 RID: 19682 RVA: 0x000190C9 File Offset: 0x000172C9
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06004CE3 RID: 19683 RVA: 0x000190CB File Offset: 0x000172CB
		private Sequence GetAnimationSequence(Transform transformObject)
		{
			return null;
		}

		// Token: 0x06004CE4 RID: 19684 RVA: 0x000190CE File Offset: 0x000172CE
		private void SubscribeButton()
		{
		}

		// Token: 0x06004CE5 RID: 19685 RVA: 0x000190D0 File Offset: 0x000172D0
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06004CE6 RID: 19686 RVA: 0x000190D2 File Offset: 0x000172D2
		private void ClosePopup()
		{
		}

		// Token: 0x06004CE7 RID: 19687 RVA: 0x000190D4 File Offset: 0x000172D4
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004CE8 RID: 19688 RVA: 0x000190D7 File Offset: 0x000172D7
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004CE9 RID: 19689 RVA: 0x000190DA File Offset: 0x000172DA
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002C54 RID: 11348
		[SerializeField]
		private MagicPassVaultRewardAnimationView _animationView;

		// Token: 0x04002C55 RID: 11349
		[SerializeField]
		private TextMeshPro _titleText;

		// Token: 0x04002C56 RID: 11350
		[SerializeField]
		private TextMeshPro _taptToContinueText;

		// Token: 0x04002C57 RID: 11351
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04002C58 RID: 11352
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04002C59 RID: 11353
		[SerializeField]
		private float _textAnimationStartDelay;

		// Token: 0x04002C5A RID: 11354
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002C5B RID: 11355
		private Sequence _sequence;
	}
}
