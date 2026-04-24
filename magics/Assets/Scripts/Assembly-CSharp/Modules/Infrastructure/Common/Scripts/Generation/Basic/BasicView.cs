using System;
using Modules.Infrastructure.DI.Injection;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Generation.Basic
{
	// Token: 0x020002C9 RID: 713
	public abstract class BasicView : MonoBehaviour, IInitializable
	{
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000CDB RID: 3291
		// (set) Token: 0x06000CDC RID: 3292
		public abstract int Id { get; set; }

		// Token: 0x06000CDD RID: 3293
		public abstract void Initialize();

		// Token: 0x06000CDE RID: 3294
		public abstract void Recycle();

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x000050A5 File Offset: 0x000032A5
		// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x000050AD File Offset: 0x000032AD
		public bool IsGameObjectDestroyed { get; protected set; }

		// Token: 0x04000605 RID: 1541
		public Action<BasicView> OnRecycleEndEvent;
	}
}
