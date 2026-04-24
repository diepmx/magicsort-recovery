using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008F8 RID: 2296
	public class MagicPassElementView : BasicView
	{
		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06004C29 RID: 19497 RVA: 0x00018E3D File Offset: 0x0001703D
		// (set) Token: 0x06004C2A RID: 19498 RVA: 0x00018E40 File Offset: 0x00017040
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

		// Token: 0x06004C2B RID: 19499 RVA: 0x00018E42 File Offset: 0x00017042
		public override void Initialize()
		{
		}

		// Token: 0x06004C2C RID: 19500 RVA: 0x00018E44 File Offset: 0x00017044
		public override void Recycle()
		{
		}

		// Token: 0x04002BAD RID: 11181
		[SerializeField]
		private int _viewId;
	}
}
