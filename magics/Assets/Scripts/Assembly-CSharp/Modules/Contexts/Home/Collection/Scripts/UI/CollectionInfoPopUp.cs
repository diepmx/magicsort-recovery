using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A95 RID: 2709
	public class CollectionInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06005C12 RID: 23570 RVA: 0x0001E059 File Offset: 0x0001C259
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005C13 RID: 23571 RVA: 0x0001E05B File Offset: 0x0001C25B
		private void UpdatePlayerView()
		{
		}

		// Token: 0x06005C14 RID: 23572 RVA: 0x0001E05D File Offset: 0x0001C25D
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06005C15 RID: 23573 RVA: 0x0001E05F File Offset: 0x0001C25F
		private void SubscribeButton()
		{
		}

		// Token: 0x06005C16 RID: 23574 RVA: 0x0001E061 File Offset: 0x0001C261
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06005C17 RID: 23575 RVA: 0x0001E063 File Offset: 0x0001C263
		private void ClosePopup()
		{
		}

		// Token: 0x06005C18 RID: 23576 RVA: 0x0001E065 File Offset: 0x0001C265
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06005C19 RID: 23577 RVA: 0x0001E067 File Offset: 0x0001C267
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005C1A RID: 23578 RVA: 0x0001E06A File Offset: 0x0001C26A
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005C1B RID: 23579 RVA: 0x0001E06D File Offset: 0x0001C26D
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400355B RID: 13659
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x0400355C RID: 13660
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x0400355D RID: 13661
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400355E RID: 13662
		[SerializeField]
		private TextMeshPro _playerLevelText;

		// Token: 0x0400355F RID: 13663
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04003560 RID: 13664
		[SerializeField]
		private TextMeshPro _collectionNameText;

		// Token: 0x04003561 RID: 13665
		[SerializeField]
		private SpriteRenderer _tokenImage;

		// Token: 0x04003562 RID: 13666
		[SerializeField]
		private ProfileSpriteConfig _profileSpriteConfig;

		// Token: 0x04003563 RID: 13667
		[SerializeField]
		private ProfileFrameView _frameView;

		// Token: 0x04003564 RID: 13668
		[SerializeField]
		private ProfileNameStyleView _nameStyleView;

		// Token: 0x04003565 RID: 13669
		private Sequence _sequence;

		// Token: 0x04003566 RID: 13670
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
