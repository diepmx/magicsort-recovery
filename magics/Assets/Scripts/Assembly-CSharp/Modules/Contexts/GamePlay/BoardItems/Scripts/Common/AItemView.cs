using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Common
{
	// Token: 0x02000413 RID: 1043
	public abstract class AItemView : MonoBehaviour, IGameObject
	{
		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06001979 RID: 6521 RVA: 0x00008BA9 File Offset: 0x00006DA9
		// (set) Token: 0x0600197A RID: 6522 RVA: 0x00008BB1 File Offset: 0x00006DB1
		public ITransform Root { get; private set; }

		// Token: 0x0600197B RID: 6523 RVA: 0x00008BBA File Offset: 0x00006DBA
		private void Awake()
		{
		}

		// Token: 0x0600197C RID: 6524
		public abstract void Initialize();

		// Token: 0x0600197D RID: 6525
		public abstract void Spawn();

		// Token: 0x0600197E RID: 6526
		public abstract void Recycle();

		// Token: 0x0600197F RID: 6527
		public abstract void Show();

		// Token: 0x06001980 RID: 6528
		public abstract void Hide();
	}
}
