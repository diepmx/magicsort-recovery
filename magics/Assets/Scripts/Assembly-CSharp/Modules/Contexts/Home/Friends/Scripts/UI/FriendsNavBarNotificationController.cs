using System;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A0A RID: 2570
	public class FriendsNavBarNotificationController : MonoBehaviour
	{
		// Token: 0x060056B8 RID: 22200 RVA: 0x0001C642 File Offset: 0x0001A842
		private void Awake()
		{
		}

		// Token: 0x060056B9 RID: 22201 RVA: 0x0001C644 File Offset: 0x0001A844
		private void OnDestroy()
		{
		}

		// Token: 0x060056BA RID: 22202 RVA: 0x0001C646 File Offset: 0x0001A846
		private void OnPageSelected(PageType pageType)
		{
		}

		// Token: 0x060056BB RID: 22203 RVA: 0x0001C648 File Offset: 0x0001A848
		private void UpdateView()
		{
		}

		// Token: 0x040031AC RID: 12716
		[SerializeField]
		private GameObject _notifContainer;

		// Token: 0x040031AD RID: 12717
		private FriendsService _friendsService;
	}
}
