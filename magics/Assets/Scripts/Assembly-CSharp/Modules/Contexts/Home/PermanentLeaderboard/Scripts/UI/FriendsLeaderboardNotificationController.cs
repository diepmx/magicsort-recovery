using System;
using Modules.Contexts.Home.Friends.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI
{
	// Token: 0x0200075B RID: 1883
	public class FriendsLeaderboardNotificationController : MonoBehaviour
	{
		// Token: 0x06003B48 RID: 15176 RVA: 0x000138E1 File Offset: 0x00011AE1
		private void Awake()
		{
		}

		// Token: 0x06003B49 RID: 15177 RVA: 0x000138E3 File Offset: 0x00011AE3
		public void FriendListTabSelected()
		{
		}

		// Token: 0x06003B4A RID: 15178 RVA: 0x000138E5 File Offset: 0x00011AE5
		private void UpdateView()
		{
		}

		// Token: 0x0400220B RID: 8715
		[SerializeField]
		private GameObject _notifContainer;

		// Token: 0x0400220C RID: 8716
		private FriendsService _friendsService;

		// Token: 0x0400220D RID: 8717
		private bool _shouldShowNotification;
	}
}
