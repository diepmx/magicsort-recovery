using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009D5 RID: 2517
	public class DeleteFriendPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x0600552E RID: 21806 RVA: 0x0001BCE3 File Offset: 0x00019EE3
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600552F RID: 21807 RVA: 0x0001BCE5 File Offset: 0x00019EE5
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005530 RID: 21808 RVA: 0x0001BCE8 File Offset: 0x00019EE8
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005531 RID: 21809 RVA: 0x0001BCEB File Offset: 0x00019EEB
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06005532 RID: 21810 RVA: 0x0001BCEE File Offset: 0x00019EEE
		private void OnEnable()
		{
		}

		// Token: 0x06005533 RID: 21811 RVA: 0x0001BCF0 File Offset: 0x00019EF0
		private void OnDisable()
		{
		}

		// Token: 0x06005534 RID: 21812 RVA: 0x0001BCF2 File Offset: 0x00019EF2
		private void OnSureButtonSelected()
		{
		}

		// Token: 0x06005535 RID: 21813 RVA: 0x0001BCF4 File Offset: 0x00019EF4
		private void OnCancelButtonSelected()
		{
		}

		// Token: 0x06005536 RID: 21814 RVA: 0x0001BCF6 File Offset: 0x00019EF6
		private void OnCloseButtonSelected()
		{
		}

		// Token: 0x040030F1 RID: 12529
		[SerializeField]
		private Button _sureButton;

		// Token: 0x040030F2 RID: 12530
		[SerializeField]
		private Button _cancelButton;

		// Token: 0x040030F3 RID: 12531
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x040030F4 RID: 12532
		[SerializeField]
		private ProfileImageView _profileImage;

		// Token: 0x040030F5 RID: 12533
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x040030F6 RID: 12534
		[SerializeField]
		private TMP_Text _removeText;

		// Token: 0x040030F7 RID: 12535
		private DeleteFriendPopupArgs _args;
	}
}
