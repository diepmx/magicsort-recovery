using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Component
{
	// Token: 0x020002B4 RID: 692
	public abstract class ABlockerItem : AItem
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00004F19 File Offset: 0x00003119
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x00004F21 File Offset: 0x00003121
		public bool IsCompleted { get; protected set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000C4C RID: 3148
		public abstract bool IsOverlay { get; }

		// Token: 0x06000C4D RID: 3149 RVA: 0x00004F2A File Offset: 0x0000312A
		public virtual bool IsAllowShuffle()
		{
			return false;
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00004F2D File Offset: 0x0000312D
		public virtual bool IsRevealable()
		{
			return false;
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00004F30 File Offset: 0x00003130
		public virtual void OnAnyBottleCompleted(BottleItem completedBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00004F32 File Offset: 0x00003132
		public virtual void OnAnyMoveStarted(BottleItem originBottle, BottleItem targetBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00004F34 File Offset: 0x00003134
		public virtual void OnAnyMoveFinished()
		{
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00004F36 File Offset: 0x00003136
		public virtual void OnWaterRotate(float rotation, Vector3 rotationRelatedWorldPosition, int index)
		{
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00004F38 File Offset: 0x00003138
		public virtual bool HasHidingWaters()
		{
			return false;
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x00004F3B File Offset: 0x0000313B
		public virtual void UndoComplete()
		{
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00004F3D File Offset: 0x0000313D
		public virtual void UndoBlockerBehavior(BottleItem originBottle, BottleItem targetBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00004F3F File Offset: 0x0000313F
		public virtual void OnBottleSelectedAsOrigin()
		{
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00004F41 File Offset: 0x00003141
		public virtual void OnBottleSelectedAsOrigin(int waterOrder)
		{
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x00004F43 File Offset: 0x00003143
		public virtual void OnBottleDeselectedAsOrigin()
		{
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00004F45 File Offset: 0x00003145
		public virtual void OnBottleDeselectedAsOrigin(int waterOrder)
		{
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00004F47 File Offset: 0x00003147
		public virtual void OnShuffleSelected()
		{
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00004F49 File Offset: 0x00003149
		public virtual void OnShuffleDeselected()
		{
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00004F4B File Offset: 0x0000314B
		public virtual void OnRevealSelected()
		{
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00004F4D File Offset: 0x0000314D
		public virtual void OnRevealDeselected()
		{
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00004F4F File Offset: 0x0000314F
		public virtual void OnBeforeUndoLastWaterPour(int waterHeight, ColorId topWaterColorId)
		{
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x00004F51 File Offset: 0x00003151
		public virtual bool IsIntersect(Vector3 worldPosition)
		{
			return false;
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00004F54 File Offset: 0x00003154
		public virtual void UpdateBounds()
		{
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x000281EC File Offset: 0x000263EC
		public virtual Vector3 GetBottleReturnOffset()
		{
			return default(Vector3);
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x00004F56 File Offset: 0x00003156
		public virtual bool HasReturnOffset()
		{
			return false;
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00004F59 File Offset: 0x00003159
		public virtual bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00004F5C File Offset: 0x0000315C
		public virtual bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00004F5F File Offset: 0x0000315F
		public virtual void OnSnitchPerformed()
		{
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x00004F61 File Offset: 0x00003161
		public virtual void OnRevealPerformed()
		{
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00004F63 File Offset: 0x00003163
		public virtual BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00004F66 File Offset: 0x00003166
		public virtual void OnOverlayItemRevealed()
		{
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00004F68 File Offset: 0x00003168
		public virtual void OnOverBoardItemRevealed()
		{
		}
	}
}
