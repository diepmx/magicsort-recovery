using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A9C RID: 2716
	public class CollectionThemeScrollContainerView : BasicView
	{
		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06005C59 RID: 23641 RVA: 0x0001E160 File Offset: 0x0001C360
		// (set) Token: 0x06005C5A RID: 23642 RVA: 0x0001E168 File Offset: 0x0001C368
		public override int Id { get; set; }

		// Token: 0x06005C5B RID: 23643 RVA: 0x0001E171 File Offset: 0x0001C371
		public override void Initialize()
		{
		}

		// Token: 0x06005C5C RID: 23644 RVA: 0x0001E173 File Offset: 0x0001C373
		public override void Recycle()
		{
		}

		// Token: 0x06005C5D RID: 23645 RVA: 0x0002A624 File Offset: 0x00028824
		public Vector3 GetSize()
		{
			return default(Vector3);
		}

		// Token: 0x04003598 RID: 13720
		[SerializeField]
		private Vector3 _size;
	}
}
