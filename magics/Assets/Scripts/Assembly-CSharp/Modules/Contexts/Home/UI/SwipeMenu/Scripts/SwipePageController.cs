using System;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ImageNS;
using UnityEngine;

namespace Modules.Contexts.Home.UI.SwipeMenu.Scripts
{
	// Token: 0x020006EE RID: 1774
	public class SwipePageController : UIElement
	{
		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x060037C7 RID: 14279 RVA: 0x00029A6C File Offset: 0x00027C6C
		public override Vector2 Size
		{
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x060037C8 RID: 14280 RVA: 0x00012876 File Offset: 0x00010A76
		public string PageName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x060037C9 RID: 14281 RVA: 0x00012879 File Offset: 0x00010A79
		// (set) Token: 0x060037CA RID: 14282 RVA: 0x00012881 File Offset: 0x00010A81
		public PageType PageType { get; private set; }

		// Token: 0x060037CB RID: 14283 RVA: 0x0001288A File Offset: 0x00010A8A
		public void SetPosition(Vector2 position)
		{
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x0001288C File Offset: 0x00010A8C
		public void SetLocalPosition(Vector2 localPosition)
		{
		}

		// Token: 0x04001F70 RID: 8048
		[SerializeField]
		private string _pageName;

		// Token: 0x04001F71 RID: 8049
		[SerializeField]
		private Image _refImageForSize;
	}
}
