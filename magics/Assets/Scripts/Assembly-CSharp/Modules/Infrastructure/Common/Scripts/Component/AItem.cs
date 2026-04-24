using System;
using System.Runtime.CompilerServices;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Component
{
	// Token: 0x020002B5 RID: 693
	public abstract class AItem
	{
		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06000C6B RID: 3179 RVA: 0x00004F72 File Offset: 0x00003172
		// (remove) Token: 0x06000C6C RID: 3180 RVA: 0x00004F74 File Offset: 0x00003174
		public event Action<AItem> OnRecycled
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

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x00004F76 File Offset: 0x00003176
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x00004F7E File Offset: 0x0000317E
		public ItemType ItemType { get; private set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00004F87 File Offset: 0x00003187
		public ITransform Root
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x00004F8A File Offset: 0x0000318A
		// (set) Token: 0x06000C71 RID: 3185 RVA: 0x00004F92 File Offset: 0x00003192
		protected AItemView View { get; private set; }

		// Token: 0x06000C72 RID: 3186 RVA: 0x00004F9B File Offset: 0x0000319B
		public void SetView(AItemView view)
		{
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00004F9D File Offset: 0x0000319D
		public void SetType(ItemType itemType)
		{
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00004F9F File Offset: 0x0000319F
		public void Initialize()
		{
		}

		// Token: 0x06000C75 RID: 3189
		protected abstract void OnInitialize();

		// Token: 0x06000C76 RID: 3190 RVA: 0x00004FA1 File Offset: 0x000031A1
		public void Spawn()
		{
		}

		// Token: 0x06000C77 RID: 3191
		protected abstract void OnSpawn();

		// Token: 0x06000C78 RID: 3192 RVA: 0x00004FA3 File Offset: 0x000031A3
		public void Recycle()
		{
		}

		// Token: 0x06000C79 RID: 3193
		protected abstract void OnRecycle();

		// Token: 0x06000C7A RID: 3194 RVA: 0x00004FA5 File Offset: 0x000031A5
		public virtual void SetPivotPosition(Vector3 localPosition)
		{
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00004FA7 File Offset: 0x000031A7
		public void SetViewOffset(Vector3 offset)
		{
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00028204 File Offset: 0x00026404
		public Vector3 GetItemPivotPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0002821C File Offset: 0x0002641C
		public Vector3 GetItemLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00028234 File Offset: 0x00026434
		public virtual Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00004FA9 File Offset: 0x000031A9
		public virtual void SetLocalPositionToOrigin()
		{
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00004FAB File Offset: 0x000031AB
		public void SetParent(ITransform parent)
		{
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00004FAD File Offset: 0x000031AD
		public void SetPosition(Vector3 position)
		{
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x00004FAF File Offset: 0x000031AF
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00004FB1 File Offset: 0x000031B1
		public virtual void SetLocalScale(Vector3 scale)
		{
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x00004FB3 File Offset: 0x000031B3
		public void SetLocalRotation(Quaternion rotation)
		{
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00004FB5 File Offset: 0x000031B5
		public virtual bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00004FB8 File Offset: 0x000031B8
		public virtual bool IsSelectableAsTarget(BottleItem originBottle, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00004FBB File Offset: 0x000031BB
		public virtual void PlayLevelEntranceAnimation()
		{
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00004FBD File Offset: 0x000031BD
		public virtual void OnBottleWatersUpdated(WaterItem topWaterItem)
		{
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00004FBF File Offset: 0x000031BF
		public virtual void OnBottleMove(int pourableHeight, bool isLeft, float moveDuration)
		{
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00004FC1 File Offset: 0x000031C1
		public virtual void OnOriginBottleReturnToInitialPosition(Selection selection)
		{
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00004FC3 File Offset: 0x000031C3
		public virtual void OnBottleCompleted()
		{
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00004FC5 File Offset: 0x000031C5
		public virtual void OnNeighbourBottleCompleted()
		{
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00004FC7 File Offset: 0x000031C7
		public virtual void OnWaterSortOrderChange(int eclipseSortOrder, int backSortOrder, bool isTopCell, bool isBottomCell)
		{
		}

		// Token: 0x06000C8E RID: 3214
		public abstract void Show();

		// Token: 0x06000C8F RID: 3215
		public abstract void Hide();

		// Token: 0x040005EB RID: 1515
		private Vector3 _pivotPosition;

		// Token: 0x040005EC RID: 1516
		private Vector3 _viewOffset;
	}
}
