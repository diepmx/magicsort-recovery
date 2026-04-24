using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Water;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Animation;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water
{
	// Token: 0x020003CE RID: 974
	public class WaterView : AItemView
	{
		// Token: 0x06001638 RID: 5688 RVA: 0x00007C36 File Offset: 0x00005E36
		public override void Initialize()
		{
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x00007C38 File Offset: 0x00005E38
		public override void Spawn()
		{
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x00007C3A File Offset: 0x00005E3A
		public void Prepare(int frontSortOrder, int backSortOrder, int bottleHeight, int bottlesAndWaterVariant, BottleOutlines bottleOutlines, bool isEllipseActivated)
		{
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x00007C3C File Offset: 0x00005E3C
		public override void Recycle()
		{
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x00007C3E File Offset: 0x00005E3E
		private void SetVariant(int variant)
		{
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x00007C40 File Offset: 0x00005E40
		public void OnBottleSelection(bool canPlayAnimation)
		{
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x00007C42 File Offset: 0x00005E42
		public void OnLevelStart()
		{
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00007C44 File Offset: 0x00005E44
		public void SetBackSortOrder(int sortOrder)
		{
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x00007C46 File Offset: 0x00005E46
		public void SetColor(ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x00007C48 File Offset: 0x00005E48
		private void KillColorChangeTweens()
		{
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x00007C4A File Offset: 0x00005E4A
		public void PlayColor(ColorAndColorId colorAndColorId, float duration)
		{
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x00007C4C File Offset: 0x00005E4C
		public void SetPivot(int height, int bottleHeight)
		{
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x00007C4E File Offset: 0x00005E4E
		public float GetPivotPositionY(int height, int bottleHeight)
		{
			return 0f;
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x00007C55 File Offset: 0x00005E55
		private void SetWaterSpriteConfigsForBottle(int bottleHeight)
		{
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x00007C57 File Offset: 0x00005E57
		private void SetTransformValuesForSprite(Transform sprite, WaterSpritePositionScale waterSpritePositionScale)
		{
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x00007C59 File Offset: 0x00005E59
		public void SetActiveTopEllipse(bool active)
		{
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x000287D4 File Offset: 0x000269D4
		public Vector3 GetTopPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x000287EC File Offset: 0x000269EC
		public Vector3 GetTopLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x00007C5B File Offset: 0x00005E5B
		public void SetEclipseSortOrder(int sortOrder)
		{
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x00007C5D File Offset: 0x00005E5D
		public int GetBelowWaterSortOrder()
		{
			return 0;
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x00007C60 File Offset: 0x00005E60
		public override void Hide()
		{
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00007C62 File Offset: 0x00005E62
		public override void Show()
		{
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x00007C64 File Offset: 0x00005E64
		public Tween PlayRise(int previousHeight, int newTargetHeight, int distanceToBottomOfTheBottle, int bottleHeight, bool isForGenerator)
		{
			return null;
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00007C67 File Offset: 0x00005E67
		public void RotateWaters(float rotation, int height, int bottomHeight, bool waterRotationAnimationExist, Vector2 notReducedTopLeftPosition, Vector2 notReducedTopRightPosition, int bottleHeight)
		{
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00007C69 File Offset: 0x00005E69
		public Tween PlayDropRatio(float duration, int currentHeight, int nextHeight)
		{
			return null;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00007C6C File Offset: 0x00005E6C
		public void SetDirectionValues(bool isLeftSide)
		{
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00007C6E File Offset: 0x00005E6E
		public WaterRotationAnimation GetWaterRotationAnimation()
		{
			return null;
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00007C71 File Offset: 0x00005E71
		public void PlayDailyBlobBelowWaterShake()
		{
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00007C73 File Offset: 0x00005E73
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x00028804 File Offset: 0x00026A04
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000C05 RID: 3077
		[SerializeField]
		private SpriteRenderer _leftSprite;

		// Token: 0x04000C06 RID: 3078
		[SerializeField]
		private SpriteRenderer _rightSprite;

		// Token: 0x04000C07 RID: 3079
		[SerializeField]
		private SpriteRenderer _belowSprite;

		// Token: 0x04000C08 RID: 3080
		[SerializeField]
		private SpriteRenderer _ellipseBack;

		// Token: 0x04000C09 RID: 3081
		[SerializeField]
		private SpriteRenderer _bodySprite;

		// Token: 0x04000C0A RID: 3082
		[SerializeField]
		private WaterShapeRenderer _ellipseFront;

		// Token: 0x04000C0B RID: 3083
		[SerializeField]
		public GameObject _pivot;

		// Token: 0x04000C0C RID: 3084
		[SerializeField]
		private Transform _snitchPivot;

		// Token: 0x04000C0D RID: 3085
		[SerializeField]
		private WaterViewConfig _waterViewConfig;

		// Token: 0x04000C0E RID: 3086
		[SerializeField]
		private WaterViewConfig _waterViewConfigVariant0;

		// Token: 0x04000C0F RID: 3087
		[SerializeField]
		private WaterViewConfig _waterViewConfigVariant1;

		// Token: 0x04000C10 RID: 3088
		[SerializeField]
		private WaterRiseAnimation _waterRiseAnimation;

		// Token: 0x04000C11 RID: 3089
		[SerializeField]
		public WaterRotationAnimation _waterRotationAnimation;

		// Token: 0x04000C12 RID: 3090
		private Tween _colorChangeTween1;

		// Token: 0x04000C13 RID: 3091
		private Tween _colorChangeTween2;

		// Token: 0x04000C14 RID: 3092
		private Tween _colorChangeTween3;

		// Token: 0x04000C15 RID: 3093
		private Tween _colorChangeTween4;

		// Token: 0x04000C16 RID: 3094
		private Tween _colorChangeTween5;

		// Token: 0x04000C17 RID: 3095
		private int _variant;
	}
}
