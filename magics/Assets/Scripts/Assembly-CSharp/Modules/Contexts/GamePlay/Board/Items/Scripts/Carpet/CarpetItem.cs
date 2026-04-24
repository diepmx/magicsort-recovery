using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Carpet
{
	// Token: 0x0200047D RID: 1149
	public class CarpetItem : ABlockerItem, IFrameUpdate
	{
		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06001F89 RID: 8073 RVA: 0x0000AD27 File Offset: 0x00008F27
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x0000AD2A File Offset: 0x00008F2A
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x0000AD2C File Offset: 0x00008F2C
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x0000AD2E File Offset: 0x00008F2E
		public void Prepare(Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, List<BottleItem> belongingBottles, int id, int blockerVariant)
		{
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x0000AD30 File Offset: 0x00008F30
		public void HideInnerItems()
		{
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x0000AD32 File Offset: 0x00008F32
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x0000AD34 File Offset: 0x00008F34
		public int GetId()
		{
			return 0;
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x0000AD37 File Offset: 0x00008F37
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x0000AD3A File Offset: 0x00008F3A
		public override bool IsSelectableAsTarget(BottleItem bottleItem, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x0000AD3D File Offset: 0x00008F3D
		public override void OnAnyBottleCompleted(BottleItem completedBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x0000AD3F File Offset: 0x00008F3F
		public override bool IsRevealable()
		{
			return false;
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x0000AD42 File Offset: 0x00008F42
		public override void OnRevealSelected()
		{
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x0000AD44 File Offset: 0x00008F44
		public override void OnRevealDeselected()
		{
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x0000AD46 File Offset: 0x00008F46
		private void Progress(bool immediate = false)
		{
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x0000AD48 File Offset: 0x00008F48
		public void FrameUpdate(float elapsedSeconds)
		{
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x0000AD4A File Offset: 0x00008F4A
		private void PlayNextQueuedReveal()
		{
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x0000AD4C File Offset: 0x00008F4C
		private void Complete()
		{
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x0000AD4E File Offset: 0x00008F4E
		private void PlayCompleteAnimation()
		{
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x0000AD50 File Offset: 0x00008F50
		public override void Show()
		{
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x0000AD52 File Offset: 0x00008F52
		public override void Hide()
		{
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x0000AD54 File Offset: 0x00008F54
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x0000AD57 File Offset: 0x00008F57
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x0000AD5A File Offset: 0x00008F5A
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x0000AD5C File Offset: 0x00008F5C
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x0000AD5F File Offset: 0x00008F5F
		public int GetBelongingBottleCount()
		{
			return 0;
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x00028EFC File Offset: 0x000270FC
		public Vector3 GetCenterPositionOfBelongingBottles()
		{
			return default(Vector3);
		}

		// Token: 0x0400110F RID: 4367
		private int _id;

		// Token: 0x04001110 RID: 4368
		private CarpetView _carpetView;

		// Token: 0x04001111 RID: 4369
		private BottleItem _belongingBottle;

		// Token: 0x04001112 RID: 4370
		private List<BottleItem> _belongingBottles;

		// Token: 0x04001113 RID: 4371
		private List<ColorId> _completedColors;

		// Token: 0x04001114 RID: 4372
		private int _initialBottleCount;

		// Token: 0x04001115 RID: 4373
		private Sequence _currentSequence;

		// Token: 0x04001116 RID: 4374
		private CustomUpdater _customUpdater;

		// Token: 0x04001117 RID: 4375
		private bool _wasPlayingWhenRequested;

		// Token: 0x04001118 RID: 4376
		private List<Sequence> _sequences;

		// Token: 0x04001119 RID: 4377
		private const float CarpetAnimationDelay = 0.84f;

		// Token: 0x0400111A RID: 4378
		private const float EvenCarpetOffset = 0.065f;

		// Token: 0x0400111B RID: 4379
		private const float QueuedCarpetAnimationDelay = 0f;

		// Token: 0x0400111C RID: 4380
		private Queue<CarpetItem.CarpetRevealAnimationData> _animationQueue;

		// Token: 0x0400111D RID: 4381
		private SortingService _sortingService;

		// Token: 0x02000E86 RID: 3718
		private class CarpetRevealAnimationData
		{
			// Token: 0x06007CF5 RID: 31989 RVA: 0x0002598A File Offset: 0x00023B8A
			public CarpetRevealAnimationData(int animationIndex, int initialBottleCount, float delay, BottleItem bottle)
			{
			}

			// Token: 0x04004584 RID: 17796
			public int AnimationIndex;

			// Token: 0x04004585 RID: 17797
			public int InitialBottleCount;

			// Token: 0x04004586 RID: 17798
			public float Delay;

			// Token: 0x04004587 RID: 17799
			public BottleItem Bottle;
		}
	}
}
