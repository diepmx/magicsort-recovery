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
	// Token: 0x0200057B RID: 1403
	public class TeamKickPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002A5E RID: 10846 RVA: 0x0000E2B6 File Offset: 0x0000C4B6
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x0000E2B8 File Offset: 0x0000C4B8
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x0000E2BB File Offset: 0x0000C4BB
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x0000E2BE File Offset: 0x0000C4BE
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x0000E2C1 File Offset: 0x0000C4C1
		private void Awake()
		{
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x0000E2C3 File Offset: 0x0000C4C3
		private void OnDestroy()
		{
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x0000E2C5 File Offset: 0x0000C4C5
		private void OnYesButtonSelected()
		{
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x0000E2C7 File Offset: 0x0000C4C7
		private void OnNoButtonSelected()
		{
		}

		// Token: 0x0400171B RID: 5915
		[SerializeField]
		private Button _yesButton;

		// Token: 0x0400171C RID: 5916
		[SerializeField]
		private Button _noButton;

		// Token: 0x0400171D RID: 5917
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x0400171E RID: 5918
		[SerializeField]
		private TMP_Text _sureText;

		// Token: 0x0400171F RID: 5919
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04001720 RID: 5920
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x04001721 RID: 5921
		private TeamKickPopupArguments _arguments;
	}
}
