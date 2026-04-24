using System;
using System.Runtime.CompilerServices;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Component
{
	// Token: 0x020002B6 RID: 694
	public abstract class AItemPart
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x00004FD1 File Offset: 0x000031D1
		// (set) Token: 0x06000C92 RID: 3218 RVA: 0x00004FD9 File Offset: 0x000031D9
		public ItemPartType ItemPartType { get; private set; }

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06000C93 RID: 3219 RVA: 0x00004FE2 File Offset: 0x000031E2
		// (remove) Token: 0x06000C94 RID: 3220 RVA: 0x00004FE4 File Offset: 0x000031E4
		public event Action<AItemPart> OnRecycled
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

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x00004FE6 File Offset: 0x000031E6
		public ITransform Root
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00004FE9 File Offset: 0x000031E9
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x00004FF1 File Offset: 0x000031F1
		protected AItemPartView View { get; private set; }

		// Token: 0x06000C98 RID: 3224 RVA: 0x00004FFA File Offset: 0x000031FA
		public void SetView(AItemPartView view)
		{
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00004FFC File Offset: 0x000031FC
		public void SetType(ItemPartType itemPartType)
		{
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00004FFE File Offset: 0x000031FE
		public void Initialize()
		{
		}

		// Token: 0x06000C9B RID: 3227
		protected abstract void OnInitialize();

		// Token: 0x06000C9C RID: 3228 RVA: 0x00005000 File Offset: 0x00003200
		public void Spawn()
		{
		}

		// Token: 0x06000C9D RID: 3229
		protected abstract void OnSpawn();

		// Token: 0x06000C9E RID: 3230 RVA: 0x00005002 File Offset: 0x00003202
		public void Recycle()
		{
		}

		// Token: 0x06000C9F RID: 3231
		protected abstract void OnRecycle();

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00005004 File Offset: 0x00003204
		public void SetParent(ITransform parent)
		{
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0002824C File Offset: 0x0002644C
		public Vector3 GetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00005006 File Offset: 0x00003206
		public void SetPosition(Vector3 position)
		{
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00005008 File Offset: 0x00003208
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0000500A File Offset: 0x0000320A
		public void SetLocalRotation(Quaternion rotation)
		{
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0000500C File Offset: 0x0000320C
		public void SetLocalScale(Vector3 scale)
		{
		}
	}
}
