using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000553 RID: 1363
	public class BadgeView : MonoBehaviour
	{
		// Token: 0x06002928 RID: 10536 RVA: 0x0000DEE6 File Offset: 0x0000C0E6
		public void Initialize(int badgeId, Sprite icon, bool selected = false)
		{
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
		public void Deactivate()
		{
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x0000DEEA File Offset: 0x0000C0EA
		private void Awake()
		{
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x0000DEEC File Offset: 0x0000C0EC
		private void OnDestroy()
		{
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x0000DEEE File Offset: 0x0000C0EE
		private void OnSelected()
		{
		}

		// Token: 0x040015ED RID: 5613
		[SerializeField]
		private SpriteRenderer _icon;

		// Token: 0x040015EE RID: 5614
		[SerializeField]
		private Button _button;

		// Token: 0x040015EF RID: 5615
		[SerializeField]
		private GameObject _selectionIndicator;

		// Token: 0x040015F0 RID: 5616
		private int _badgeId;
	}
}
