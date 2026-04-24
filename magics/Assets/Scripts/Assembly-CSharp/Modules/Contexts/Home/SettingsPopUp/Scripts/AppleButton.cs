using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.SettingsPopUp.Scripts
{
	// Token: 0x020006D8 RID: 1752
	public class AppleButton : MonoBehaviour
	{
		// Token: 0x060036FB RID: 14075 RVA: 0x0001242C File Offset: 0x0001062C
		public void Awake()
		{
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x0001242E File Offset: 0x0001062E
		public void OnDestroy()
		{
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x00012430 File Offset: 0x00010630
		private void UpdateView()
		{
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x00012432 File Offset: 0x00010632
		private void OnButtonClick()
		{
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x00012434 File Offset: 0x00010634
		private void Login()
		{
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x00012436 File Offset: 0x00010636
		private void Disconnect()
		{
		}

		// Token: 0x04001EE2 RID: 7906
		[SerializeField]
		private GameObject _signOutGameObject;

		// Token: 0x04001EE3 RID: 7907
		[SerializeField]
		private GameObject _signInGameObject;

		// Token: 0x04001EE4 RID: 7908
		[SerializeField]
		private Button _signInButton;

		// Token: 0x04001EE5 RID: 7909
		[SerializeField]
		private Button _signOutButton;

		// Token: 0x04001EE6 RID: 7910
		private bool _isLoggedIn;
	}
}
