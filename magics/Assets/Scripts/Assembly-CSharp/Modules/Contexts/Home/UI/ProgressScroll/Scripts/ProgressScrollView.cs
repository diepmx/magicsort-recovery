using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.ProgressScroll.Scripts
{
	// Token: 0x020006F2 RID: 1778
	public class ProgressScrollView : BasicView
	{
		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x060037FB RID: 14331 RVA: 0x0001291A File Offset: 0x00010B1A
		// (set) Token: 0x060037FC RID: 14332 RVA: 0x0001291D File Offset: 0x00010B1D
		public override int Id
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x060037FD RID: 14333 RVA: 0x00029AB4 File Offset: 0x00027CB4
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060037FE RID: 14334 RVA: 0x0001291F File Offset: 0x00010B1F
		public override void Initialize()
		{
		}

		// Token: 0x060037FF RID: 14335 RVA: 0x00012921 File Offset: 0x00010B21
		public void SetModel(ProgressScrollViewModel levelPopUpRowModel)
		{
		}

		// Token: 0x06003800 RID: 14336 RVA: 0x00012923 File Offset: 0x00010B23
		public void Awake()
		{
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x00012925 File Offset: 0x00010B25
		public void OnDestroy()
		{
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x00012927 File Offset: 0x00010B27
		public override void Recycle()
		{
		}

		// Token: 0x04001F8E RID: 8078
		[SerializeField]
		private int _id;

		// Token: 0x04001F8F RID: 8079
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x04001F90 RID: 8080
		[SerializeField]
		private TextMeshPro _levelText;
	}
}
