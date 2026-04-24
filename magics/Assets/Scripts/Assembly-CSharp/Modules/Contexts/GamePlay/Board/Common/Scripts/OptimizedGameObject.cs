using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x02000493 RID: 1171
	public class OptimizedGameObject : BasicGameObject
	{
		// Token: 0x1400003D RID: 61
		// (add) Token: 0x0600207D RID: 8317 RVA: 0x0000B0C4 File Offset: 0x000092C4
		// (remove) Token: 0x0600207E RID: 8318 RVA: 0x0000B0C6 File Offset: 0x000092C6
		public event Action<OptimizedGameObject> OnRecycled
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x0000B0C8 File Offset: 0x000092C8
		public void Spawn()
		{
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x0000B0CA File Offset: 0x000092CA
		public void Recycle()
		{
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x0000B0CC File Offset: 0x000092CC
		public void SetParent(ITransform parent)
		{
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x0000B0CE File Offset: 0x000092CE
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x0000B0D0 File Offset: 0x000092D0
		public void SetPosition(Vector3 position)
		{
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x0000B0D2 File Offset: 0x000092D2
		public void SetLocalRotation(Quaternion rotation)
		{
		}

		// Token: 0x04001169 RID: 4457
		public const string DefaultName = "OptimizedGameObject";
	}
}
