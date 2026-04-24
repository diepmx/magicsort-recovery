using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.DI.Injection;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x0200017D RID: 381
	public abstract class ScrollViewAdapter : MonoBehaviour, IInitializable
	{
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600094F RID: 2383
		public abstract int Count { get; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00004121 File Offset: 0x00002321
		public virtual bool UseSizeOfPerPrefab
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000951 RID: 2385
		public abstract void Initialize();

		// Token: 0x06000952 RID: 2386
		public abstract Vector3 GetElementSize();

		// Token: 0x06000953 RID: 2387 RVA: 0x00027FDC File Offset: 0x000261DC
		public virtual Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x06000954 RID: 2388
		public abstract BasicView GetView(int index = -1);

		// Token: 0x06000955 RID: 2389
		public abstract void UpdateView(BasicView view, int index);

		// Token: 0x06000956 RID: 2390
		public abstract void UpdateView(BasicView basicView, object viewModel);

		// Token: 0x06000957 RID: 2391
		public abstract void Reverse();

		// Token: 0x040004E9 RID: 1257
		[SerializeField]
		protected bool _useSizeOfPerPrefab;
	}
}
