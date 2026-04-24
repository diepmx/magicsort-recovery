using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200058B RID: 1419
	public class TeamUpdateMemberRolePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002ACA RID: 10954 RVA: 0x0000E463 File Offset: 0x0000C663
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x0000E465 File Offset: 0x0000C665
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x0000E468 File Offset: 0x0000C668
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x0000E46B File Offset: 0x0000C66B
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x0000E46E File Offset: 0x0000C66E
		private void InitializeVisuals()
		{
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x0000E470 File Offset: 0x0000C670
		private void Awake()
		{
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x0000E472 File Offset: 0x0000C672
		private void OnDestroy()
		{
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x0000E474 File Offset: 0x0000C674
		private void OnYesButtonSelected()
		{
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x0000E476 File Offset: 0x0000C676
		private void OnNoButtonSelected()
		{
		}

		// Token: 0x04001766 RID: 5990
		[SerializeField]
		private Button _yesButton;

		// Token: 0x04001767 RID: 5991
		[SerializeField]
		private Button _noButton;

		// Token: 0x04001768 RID: 5992
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x04001769 RID: 5993
		[SerializeField]
		private TMP_Text _titleText;

		// Token: 0x0400176A RID: 5994
		[SerializeField]
		private TMP_Text _sureText;

		// Token: 0x0400176B RID: 5995
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x0400176C RID: 5996
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x0400176D RID: 5997
		[SerializeField]
		private GameObject _demoteImage;

		// Token: 0x0400176E RID: 5998
		private TeamUpdateMemberRolePopupArguments _arguments;
	}
}
