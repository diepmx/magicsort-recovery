using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000AA4 RID: 2724
	public class CollectionTokenPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06005C86 RID: 23686 RVA: 0x0001E215 File Offset: 0x0001C415
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005C87 RID: 23687 RVA: 0x0001E217 File Offset: 0x0001C417
		private void CreateToken(CollectionViewModel viewModel)
		{
		}

		// Token: 0x06005C88 RID: 23688 RVA: 0x0001E219 File Offset: 0x0001C419
		private void UpdatePlayerView()
		{
		}

		// Token: 0x06005C89 RID: 23689 RVA: 0x0001E21B File Offset: 0x0001C41B
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005C8A RID: 23690 RVA: 0x0001E21E File Offset: 0x0001C41E
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005C8B RID: 23691 RVA: 0x0001E221 File Offset: 0x0001C421
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040035C0 RID: 13760
		[SerializeField]
		private ProfileSpriteConfig _profileSpriteConfig;

		// Token: 0x040035C1 RID: 13761
		[SerializeField]
		private TextMeshPro _tokenName;

		// Token: 0x040035C2 RID: 13762
		[SerializeField]
		private SpriteRenderer _tokenImage;

		// Token: 0x040035C3 RID: 13763
		[SerializeField]
		private TextMeshPro _collectionName;

		// Token: 0x040035C4 RID: 13764
		[SerializeField]
		private TextMeshPro _playerLevelText;

		// Token: 0x040035C5 RID: 13765
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x040035C6 RID: 13766
		[SerializeField]
		private Transform _tokenParent;

		// Token: 0x040035C7 RID: 13767
		[SerializeField]
		private Transform _staticTokenParent;

		// Token: 0x040035C8 RID: 13768
		[SerializeField]
		private Transform _uiTokenParent;

		// Token: 0x040035C9 RID: 13769
		[SerializeField]
		private TextMeshPro _infoText;

		// Token: 0x040035CA RID: 13770
		[SerializeField]
		private ProfileFrameView _frameView;

		// Token: 0x040035CB RID: 13771
		[SerializeField]
		private ProfileNameStyleView _nameStyleView;

		// Token: 0x040035CC RID: 13772
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x040035CD RID: 13773
		private const string complete_text_localization_term = "CollectionCompleteThemes";
	}
}
