using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Common
{
	// Token: 0x02000412 RID: 1042
	public abstract class AItemPartView : MonoBehaviour, IGameObject
	{
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06001972 RID: 6514 RVA: 0x00008B8E File Offset: 0x00006D8E
		// (set) Token: 0x06001973 RID: 6515 RVA: 0x00008B96 File Offset: 0x00006D96
		public ITransform Root { get; private set; }

		// Token: 0x06001974 RID: 6516 RVA: 0x00008B9F File Offset: 0x00006D9F
		private void Awake()
		{
		}

		// Token: 0x06001975 RID: 6517
		public abstract void Initialize();

		// Token: 0x06001976 RID: 6518
		public abstract void Spawn();

		// Token: 0x06001977 RID: 6519
		public abstract void Recycle();
	}
}
