using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000725 RID: 1829
	public class ProfileEnterNamePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06003976 RID: 14710 RVA: 0x0001302D File Offset: 0x0001122D
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x0001302F File Offset: 0x0001122F
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003978 RID: 14712 RVA: 0x00013032 File Offset: 0x00011232
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x00013035 File Offset: 0x00011235
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x00013038 File Offset: 0x00011238
		private void UpdateContinueButtonVisual(string name)
		{
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x0001303A File Offset: 0x0001123A
		private void UpdateCloseButtonVisibility()
		{
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x0001303C File Offset: 0x0001123C
		private bool HasInternetConnection()
		{
			return false;
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x0001303F File Offset: 0x0001123F
		private bool IsNameInputValid(string name)
		{
			return false;
		}

		// Token: 0x040020C4 RID: 8388
		[SerializeField]
		private TMP_InputField _inputField;

		// Token: 0x040020C5 RID: 8389
		[SerializeField]
		private EditProfileNamePlaceHolder _inputNamePlaceHolder;

		// Token: 0x040020C6 RID: 8390
		[SerializeField]
		private Transform _enterHeaderParent;

		// Token: 0x040020C7 RID: 8391
		[SerializeField]
		private Transform _enterInfoParent;

		// Token: 0x040020C8 RID: 8392
		[SerializeField]
		private Transform _changeHeaderParent;

		// Token: 0x040020C9 RID: 8393
		[SerializeField]
		private Transform _changeInfoParent;

		// Token: 0x040020CA RID: 8394
		[SerializeField]
		private Button _greenButton;

		// Token: 0x040020CB RID: 8395
		[SerializeField]
		private Button _grayButton;

		// Token: 0x040020CC RID: 8396
		[SerializeField]
		private Transform _closeButtonParent;

		// Token: 0x040020CD RID: 8397
		private bool _isForceEnter;

		// Token: 0x040020CE RID: 8398
		private bool _isFirstForce;

		// Token: 0x040020CF RID: 8399
		private TaskCompletionSource<bool> popupDisplayFlow;
	}
}
