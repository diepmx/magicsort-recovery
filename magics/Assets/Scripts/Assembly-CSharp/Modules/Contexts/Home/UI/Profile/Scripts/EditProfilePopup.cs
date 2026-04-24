using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000722 RID: 1826
	public class EditProfilePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x0600395C RID: 14684 RVA: 0x00012FBB File Offset: 0x000111BB
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x00012FBD File Offset: 0x000111BD
		private void OnProfileSpriteSelected(string id)
		{
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x00012FBF File Offset: 0x000111BF
		private void SetSaveButtonActive(bool isActive)
		{
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x00012FC1 File Offset: 0x000111C1
		private void OnAvatarTabSelected()
		{
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x00012FC3 File Offset: 0x000111C3
		private void OnTokenTabSelected()
		{
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x00012FC5 File Offset: 0x000111C5
		private void OnFrameTabSelected()
		{
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x00012FC7 File Offset: 0x000111C7
		private void OnNameTabSelected()
		{
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x00012FC9 File Offset: 0x000111C9
		private void ActivateTab(Transform tabParent)
		{
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x00012FCB File Offset: 0x000111CB
		private void UpdateCloseButtonVisibility()
		{
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x00012FCD File Offset: 0x000111CD
		private bool HasInternetConnection()
		{
			return false;
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x00012FD0 File Offset: 0x000111D0
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x00012FD3 File Offset: 0x000111D3
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x00012FD6 File Offset: 0x000111D6
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040020AE RID: 8366
		[SerializeField]
		private ProfileSpriteSelectionContainer _profileSpriteSelectionContainer;

		// Token: 0x040020AF RID: 8367
		[SerializeField]
		private ProfileTokenSelectionContainer _profileTokenSelectionContainer;

		// Token: 0x040020B0 RID: 8368
		[SerializeField]
		private ProfileFrameSelectionContainer _profileFrameSelectionContainer;

		// Token: 0x040020B1 RID: 8369
		[SerializeField]
		private ProfileNameStyleSelectionContainer _profileNameStyleSelectionContainer;

		// Token: 0x040020B2 RID: 8370
		[SerializeField]
		private Transform _closeButtonParent;

		// Token: 0x040020B3 RID: 8371
		[SerializeField]
		private Button _activeSaveButton;

		// Token: 0x040020B4 RID: 8372
		[SerializeField]
		private Button _deactiveSaveButton;

		// Token: 0x040020B5 RID: 8373
		[SerializeField]
		private Button _avatarButton;

		// Token: 0x040020B6 RID: 8374
		[SerializeField]
		private Transform _avatarTabParent;

		// Token: 0x040020B7 RID: 8375
		[SerializeField]
		private Button _tokenButton;

		// Token: 0x040020B8 RID: 8376
		[SerializeField]
		private Transform _tokenTabParent;

		// Token: 0x040020B9 RID: 8377
		[SerializeField]
		private Button _frameButton;

		// Token: 0x040020BA RID: 8378
		[SerializeField]
		private Transform _frameTabParent;

		// Token: 0x040020BB RID: 8379
		[SerializeField]
		private Button _nameButton;

		// Token: 0x040020BC RID: 8380
		[SerializeField]
		private Transform _nameTabParent;

		// Token: 0x040020BD RID: 8381
		private TaskCompletionSource<bool> popupDisplayFlow;

		// Token: 0x040020BE RID: 8382
		private bool _isForceEnter;

		// Token: 0x040020BF RID: 8383
		private bool _isFirstForce;
	}
}
