using System;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Toolbar.Scripts
{
	// Token: 0x020006EA RID: 1770
	[Serializable]
	public class ToolbarTextModel
	{
		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x060037A9 RID: 14249 RVA: 0x000127C9 File Offset: 0x000109C9
		// (set) Token: 0x060037AA RID: 14250 RVA: 0x000127D1 File Offset: 0x000109D1
		public ToolbarContext ToolbarContext { get; set; }

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x060037AB RID: 14251 RVA: 0x000127DA File Offset: 0x000109DA
		// (set) Token: 0x060037AC RID: 14252 RVA: 0x000127E2 File Offset: 0x000109E2
		public Vector2 TextMinMaxSize { get; set; }

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x060037AD RID: 14253 RVA: 0x000127EB File Offset: 0x000109EB
		// (set) Token: 0x060037AE RID: 14254 RVA: 0x000127F3 File Offset: 0x000109F3
		public Color TextColor { get; set; }

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x060037AF RID: 14255 RVA: 0x000127FC File Offset: 0x000109FC
		// (set) Token: 0x060037B0 RID: 14256 RVA: 0x00012804 File Offset: 0x00010A04
		public float TextFontSize { get; set; }

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x060037B1 RID: 14257 RVA: 0x0001280D File Offset: 0x00010A0D
		// (set) Token: 0x060037B2 RID: 14258 RVA: 0x00012815 File Offset: 0x00010A15
		public Vector2 TextOffsetFromCenter { get; set; }

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x060037B3 RID: 14259 RVA: 0x0001281E File Offset: 0x00010A1E
		// (set) Token: 0x060037B4 RID: 14260 RVA: 0x00012826 File Offset: 0x00010A26
		public Vector2 Padding { get; set; }
	}
}
