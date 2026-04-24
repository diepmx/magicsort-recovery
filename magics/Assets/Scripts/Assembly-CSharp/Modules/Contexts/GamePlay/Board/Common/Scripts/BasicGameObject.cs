using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x02000487 RID: 1159
	public class BasicGameObject : MonoBehaviour, IGameObject
	{
		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x0000AE51 File Offset: 0x00009051
		// (set) Token: 0x06001FE2 RID: 8162 RVA: 0x0000AE59 File Offset: 0x00009059
		public ITransform Root { get; private set; }

		// Token: 0x06001FE3 RID: 8163 RVA: 0x0000AE62 File Offset: 0x00009062
		private void Awake()
		{
		}
	}
}
