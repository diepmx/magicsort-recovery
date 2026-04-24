using System;
using System.Runtime.CompilerServices;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems
{
	// Token: 0x0200007A RID: 122
	public abstract class EditorAItem
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000243 RID: 579 RVA: 0x000029EC File Offset: 0x00000BEC
		// (remove) Token: 0x06000244 RID: 580 RVA: 0x000029EE File Offset: 0x00000BEE
		public event Action<EditorAItem> OnRecycled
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

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000245 RID: 581 RVA: 0x000029F0 File Offset: 0x00000BF0
		// (set) Token: 0x06000246 RID: 582 RVA: 0x000029F8 File Offset: 0x00000BF8
		public ItemType ItemType { get; private set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00002A01 File Offset: 0x00000C01
		public ITransform Root
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00002A04 File Offset: 0x00000C04
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00002A0C File Offset: 0x00000C0C
		protected EditorAItemView View { get; private set; }

		// Token: 0x0600024A RID: 586 RVA: 0x00002A15 File Offset: 0x00000C15
		public void SetView(EditorAItemView view)
		{
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00002A17 File Offset: 0x00000C17
		public void SetType(ItemType itemType)
		{
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00002A19 File Offset: 0x00000C19
		public void Initialize()
		{
		}

		// Token: 0x0600024D RID: 589
		protected abstract void OnInitialize();

		// Token: 0x0600024E RID: 590 RVA: 0x00002A1B File Offset: 0x00000C1B
		public void Spawn()
		{
		}

		// Token: 0x0600024F RID: 591
		protected abstract void OnSpawn();

		// Token: 0x06000250 RID: 592 RVA: 0x00002A1D File Offset: 0x00000C1D
		public void Recycle()
		{
		}

		// Token: 0x06000251 RID: 593
		protected abstract void OnRecycle();

		// Token: 0x06000252 RID: 594 RVA: 0x00002A1F File Offset: 0x00000C1F
		public void SetParent(ITransform parent)
		{
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00002A21 File Offset: 0x00000C21
		public void SetPosition(Vector3 position)
		{
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00002A23 File Offset: 0x00000C23
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0002785C File Offset: 0x00025A5C
		public Vector3 GetLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00002A25 File Offset: 0x00000C25
		public void SetLocalScale(Vector3 scale)
		{
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00002A27 File Offset: 0x00000C27
		public void SetLocalRotation(Quaternion rotation)
		{
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00002A29 File Offset: 0x00000C29
		public virtual bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06000259 RID: 601
		public abstract void Show();

		// Token: 0x0600025A RID: 602
		public abstract void Hide();
	}
}
