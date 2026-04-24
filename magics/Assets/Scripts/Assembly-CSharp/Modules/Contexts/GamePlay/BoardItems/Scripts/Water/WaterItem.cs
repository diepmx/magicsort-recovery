using System;
using BakedFluid;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Water;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Animation;
using Modules.Infrastructure.Common.Scripts.Component;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water
{
	// Token: 0x020003CA RID: 970
	public class WaterItem : AItem
	{
		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x00007B86 File Offset: 0x00005D86
		// (set) Token: 0x060015F2 RID: 5618 RVA: 0x00007B8E File Offset: 0x00005D8E
		public int Height { get; private set; }

		// Token: 0x060015F3 RID: 5619 RVA: 0x00007B97 File Offset: 0x00005D97
		protected override void OnInitialize()
		{
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x00007B99 File Offset: 0x00005D99
		protected override void OnSpawn()
		{
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x00007B9B File Offset: 0x00005D9B
		public void Prepare(Vector3 viewOffset, int frontSortOrder, int backSortOrder, int bottleHeight, int height, int index, ColorAndColorId colorAndColorId, bool isVisible, int bottlesAndWaterVariant, BottleOutlines bottleOutlines)
		{
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x00007B9D File Offset: 0x00005D9D
		protected override void OnRecycle()
		{
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x00007B9F File Offset: 0x00005D9F
		public void SetActiveTopEllipse(bool active)
		{
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00007BA1 File Offset: 0x00005DA1
		public void PlayColor(ColorAndColorId colorAndColorId, float duration)
		{
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x000286FC File Offset: 0x000268FC
		public Vector3 GetTopPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x00028714 File Offset: 0x00026914
		public Vector3 GetTopLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x00007BA3 File Offset: 0x00005DA3
		public void OnBottleSelection(bool hasBlockerInWater)
		{
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00007BA5 File Offset: 0x00005DA5
		public void OnLevelStart()
		{
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x0002872C File Offset: 0x0002692C
		public Vector3 GetMidPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x00007BA7 File Offset: 0x00005DA7
		public override void Hide()
		{
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x00007BA9 File Offset: 0x00005DA9
		public void SetEclipseSortOrder(int sortOrder)
		{
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x00007BAB File Offset: 0x00005DAB
		public void PlayDailyBlobBelowWaterShake()
		{
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x00007BAD File Offset: 0x00005DAD
		public void DecreaseHeight(int targetHeight, int watersHeightBelow, int bottleHeight)
		{
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x00007BAF File Offset: 0x00005DAF
		public override void Show()
		{
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x00007BB1 File Offset: 0x00005DB1
		public float GetBottomPivotPosition(int bottleHeight)
		{
			return 0f;
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x00007BB8 File Offset: 0x00005DB8
		public void SetPivot(int height, int bottleHeight)
		{
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x00007BBA File Offset: 0x00005DBA
		public Tween PlayRise(int previousHeight, int newTargetHeight, int distanceToBottomOfTheBottle, int bottleHeight, bool isForGenerator = false)
		{
			return null;
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x00007BBD File Offset: 0x00005DBD
		public void SetTargetHeight(int targetHeight, int watersHeightBelow, int bottleHeight)
		{
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x00007BBF File Offset: 0x00005DBF
		public Tween PlayDropRatio(float duration, int currentHeight, int nextHeight)
		{
			return null;
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x00007BC2 File Offset: 0x00005DC2
		public void RotateWaters(float rotation, int waterCountBelow, int bottomHeight, bool waterRotationAnimationExist, Vector2 notReducedTopLeftPosition, Vector2 notReducedTopRightPosition, int bottleHeight, WaterItem previousWater, BottleAnimationConfig bottleAnimationConfig)
		{
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x00028744 File Offset: 0x00026944
		public Vector3 GetWoodBoxKeyPositionValuesForWater(WaterItem previousWater, float rotation, BottleAnimationConfig bottleAnimationConfig, Vector3 bottleRootPosition)
		{
			return default(Vector3);
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x00007BC4 File Offset: 0x00005DC4
		public WaterRotationAnimation GetWaterRotationAnimation()
		{
			return null;
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x00007BC7 File Offset: 0x00005DC7
		public void SetBackSortOrder(int sortOrder)
		{
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x00007BC9 File Offset: 0x00005DC9
		public void SetDirectionValues(bool isLeftSide)
		{
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x00007BCB File Offset: 0x00005DCB
		public int GetBelowWaterSortOrder()
		{
			return 0;
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x00007BCE File Offset: 0x00005DCE
		public int GetEllipseSortOrder()
		{
			return 0;
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x00007BD1 File Offset: 0x00005DD1
		public void SetWaterOrder(int order)
		{
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x00007BD3 File Offset: 0x00005DD3
		public int GetWaterOrder()
		{
			return 0;
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x00007BD6 File Offset: 0x00005DD6
		public void SetHeight(int height)
		{
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x00007BD8 File Offset: 0x00005DD8
		public bool IsVisible()
		{
			return false;
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x00007BDB File Offset: 0x00005DDB
		public void SetVisible(bool isVisible)
		{
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00007BDD File Offset: 0x00005DDD
		public void SetColor(ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x00007BDF File Offset: 0x00005DDF
		public ColorAndColorId GetColorAndColorId()
		{
			return null;
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x0002875C File Offset: 0x0002695C
		public ColorId GetColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x00028774 File Offset: 0x00026974
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000BD7 RID: 3031
		private WaterView _waterView;

		// Token: 0x04000BD8 RID: 3032
		private int _waterOrderFromTheTop;

		// Token: 0x04000BD9 RID: 3033
		private bool _isVisible;

		// Token: 0x04000BDA RID: 3034
		private ColorAndColorId _colorAndColorId;

		// Token: 0x04000BDB RID: 3035
		private int _targetHeight;

		// Token: 0x04000BDC RID: 3036
		private int _watersHeightBelow;
	}
}
