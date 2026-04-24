using System;
using Modules.Contexts.Home.Friends.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.UI.SettingsPopUp.Scripts
{
	// Token: 0x0200071E RID: 1822
	public class FacebookButton : MonoBehaviour
	{
		// Token: 0x06003948 RID: 14664 RVA: 0x00012F7B File Offset: 0x0001117B
		public void Awake()
		{
		}

		// Token: 0x06003949 RID: 14665 RVA: 0x00012F7D File Offset: 0x0001117D
		public void OnDestroy()
		{
		}

		// Token: 0x0600394A RID: 14666 RVA: 0x00012F7F File Offset: 0x0001117F
		private void UpdateView()
		{
		}

		// Token: 0x0600394B RID: 14667 RVA: 0x00012F81 File Offset: 0x00011181
		private void OnButtonClick()
		{
		}

		// Token: 0x0600394C RID: 14668 RVA: 0x00012F83 File Offset: 0x00011183
		private void Login()
		{
		}

		// Token: 0x0600394D RID: 14669 RVA: 0x00012F85 File Offset: 0x00011185
		private void Disconnect()
		{
		}

		// Token: 0x0600394E RID: 14670 RVA: 0x00012F87 File Offset: 0x00011187
		private void InitializeRewardContainer()
		{
		}

		// Token: 0x0400209C RID: 8348
		[SerializeField]
		private GameObject _signOutGameObject;

		// Token: 0x0400209D RID: 8349
		[SerializeField]
		private GameObject _signInGameObject;

		// Token: 0x0400209E RID: 8350
		[SerializeField]
		private Button _signInButton;

		// Token: 0x0400209F RID: 8351
		[SerializeField]
		private Button _signOutButton;

		// Token: 0x040020A0 RID: 8352
		[SerializeField]
		private Transform _signInIcon;

		// Token: 0x040020A1 RID: 8353
		[SerializeField]
		private Transform _signOutIcon;

		// Token: 0x040020A2 RID: 8354
		[SerializeField]
		private GameObject _rewardContainer;

		// Token: 0x040020A3 RID: 8355
		[SerializeField]
		private FacebookSignInRewardView _rewardView;

		// Token: 0x040020A4 RID: 8356
		[SerializeField]
		private RectTransform _signInLabelRect;

		// Token: 0x040020A5 RID: 8357
		[SerializeField]
		private float _defaultWidthSignInRect;

		// Token: 0x040020A6 RID: 8358
		[SerializeField]
		private float _noRewardsWidthSignInRect;

		// Token: 0x040020A7 RID: 8359
		private bool _isLoggedIn;
	}
}
