using System;
using BakedFluid;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Water;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Animation
{
	// Token: 0x020003DC RID: 988
	public class WaterRotationAnimation : MonoBehaviour
	{
		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600168F RID: 5775 RVA: 0x00007E13 File Offset: 0x00006013
		// (set) Token: 0x06001690 RID: 5776 RVA: 0x00007E1B File Offset: 0x0000601B
		public BottleOutlines BottleOutlines { get; set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06001691 RID: 5777 RVA: 0x00007E24 File Offset: 0x00006024
		// (set) Token: 0x06001692 RID: 5778 RVA: 0x00007E2C File Offset: 0x0000602C
		public int BottleHeight { get; set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06001693 RID: 5779 RVA: 0x00007E35 File Offset: 0x00006035
		// (set) Token: 0x06001694 RID: 5780 RVA: 0x00007E3D File Offset: 0x0000603D
		public Vector2 NotReducedTopLeftPosition { get; private set; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06001695 RID: 5781 RVA: 0x00007E46 File Offset: 0x00006046
		// (set) Token: 0x06001696 RID: 5782 RVA: 0x00007E4E File Offset: 0x0000604E
		public Vector2 NotReducedTopRightPosition { get; private set; }

		// Token: 0x06001697 RID: 5783 RVA: 0x00007E57 File Offset: 0x00006057
		public void SetDropRatio(float ratio)
		{
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x00007E59 File Offset: 0x00006059
		private WaterRegularRotationConfig GetVariant(int variant)
		{
			return null;
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x00007E5C File Offset: 0x0000605C
		public void RotateWaters(float degree, int height, int bottomHeight, bool waterRotationAnimationExist, Vector2 notReducedTopLeftPosition, Vector2 notReducedTopRightPosition, WaterPivotPositionsByBottleHeight valuesByDegrees, int variant)
		{
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x00007E5E File Offset: 0x0000605E
		public Tween PlayDropRatio(float duration, float currentHeight, float nextHeight)
		{
			return null;
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x00007E61 File Offset: 0x00006061
		public void StopDropRatio()
		{
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x00007E63 File Offset: 0x00006063
		public void SetDirectionValues(bool isLeftSide)
		{
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x0002881C File Offset: 0x00026A1C
		private ValueTuple<Vector3, Vector3> GetIntersectedPoints(Vector3 topLeft, Vector3 topRight, int waterBottom)
		{
			return default(ValueTuple<Vector3, Vector3>);
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x00028834 File Offset: 0x00026A34
		private ValueTuple<Vector3, Vector3> GetRotatedTopLine(Vector2 topRight, Vector2 topLeft, float rotation, float waterHeight, int pourableWaterHeight)
		{
			return default(ValueTuple<Vector3, Vector3>);
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x00007E65 File Offset: 0x00006065
		public void Dispose()
		{
		}

		// Token: 0x04000C3D RID: 3133
		public bool _isLeftSide;

		// Token: 0x04000C3E RID: 3134
		[SerializeField]
		private WaterRegularRotationConfig _config;

		// Token: 0x04000C3F RID: 3135
		[SerializeField]
		private WaterRegularRotationConfig _configVariant1;

		// Token: 0x04000C40 RID: 3136
		[SerializeField]
		private SpriteShapeCustomControllerConfig _spriteShapeCustomControllerConfig;

		// Token: 0x04000C41 RID: 3137
		private float _reduceRatio;

		// Token: 0x04000C42 RID: 3138
		private Tween _reduceRatioTween;

		// Token: 0x04000C43 RID: 3139
		private bool _isReduceRatioPlaying;
	}
}
