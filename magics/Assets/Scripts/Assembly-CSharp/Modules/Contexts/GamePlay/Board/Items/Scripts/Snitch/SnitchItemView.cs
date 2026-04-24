using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.Snitch.Scripts;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Snitch
{
	// Token: 0x02000446 RID: 1094
	public class SnitchItemView : AItemView
	{
		// Token: 0x06001C2C RID: 7212 RVA: 0x00009B14 File Offset: 0x00007D14
		public override void Initialize()
		{
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x00009B16 File Offset: 0x00007D16
		public override void Spawn()
		{
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x00009B18 File Offset: 0x00007D18
		public override void Recycle()
		{
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x00009B1A File Offset: 0x00007D1A
		public override void Show()
		{
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x00009B1C File Offset: 0x00007D1C
		public override void Hide()
		{
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x00009B1E File Offset: 0x00007D1E
		public bool IsVisible()
		{
			return false;
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x00009B21 File Offset: 0x00007D21
		public void Prepare(SnitchItemType type, Sorting sorting)
		{
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x00009B23 File Offset: 0x00007D23
		private void UpdateView()
		{
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x00009B25 File Offset: 0x00007D25
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00009B27 File Offset: 0x00007D27
		public string GetRiseWarpAnimation(int snitchIndex)
		{
			return null;
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x00009B2A File Offset: 0x00007D2A
		public string GetRiseWingAnimation(int snitchIndex)
		{
			return null;
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x00009B2D File Offset: 0x00007D2D
		public string GetSitRiseAnimation(int snitchIndex)
		{
			return null;
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x00009B30 File Offset: 0x00007D30
		private void Update()
		{
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x00009B32 File Offset: 0x00007D32
		private void RotateTowardsDirection()
		{
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x00009B34 File Offset: 0x00007D34
		public float GetSnitchDynamicHitDuration(Vector3 targetPos, int snitchIndex)
		{
			return 0f;
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x00009B3B File Offset: 0x00007D3B
		public float GetSnitchSitDynamicDuration(Vector3 startPos, Vector3 targetPos)
		{
			return 0f;
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x00009B42 File Offset: 0x00007D42
		public float GetSnitchHitDynamicDuration(Vector3[] path, Vector3 startPos, Vector3 targetPos)
		{
			return 0f;
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x00009B49 File Offset: 0x00007D49
		private void UpdateSway()
		{
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x00009B4B File Offset: 0x00007D4B
		private void UpdateWarpTransform()
		{
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x00009B4D File Offset: 0x00007D4D
		private Transform GetWarpTransform()
		{
			return null;
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x00009B50 File Offset: 0x00007D50
		private Tween PlaySwayIntensity(float duration, float intensity, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x00009B53 File Offset: 0x00007D53
		public Sequence PlayRise(int snitchIndex, Vector3 targetPosition)
		{
			return null;
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x00009B56 File Offset: 0x00007D56
		public Sequence PlaySitRise(int snitchIndex, Vector3 targetPosition)
		{
			return null;
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x00009B59 File Offset: 0x00007D59
		public Sequence PlaySit(int snitchIndex, AItem targetItem, SnitchSpawnInfo spawnInfo, bool hasValidBlockerForSitFx, Action onComplete)
		{
			return null;
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x00009B5C File Offset: 0x00007D5C
		public Sequence PlayHit(int snitchIndex, AItem targetMoveItem, Vector3 targetBottleRoot, Action onComplete)
		{
			return null;
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x00009B5F File Offset: 0x00007D5F
		public Sequence PlaySnitchOutOfBottle(AItem targetItem, BottleItem belongingBottle, int targetBottleRowIndex, Vector3 snitchTargetHitPosition, Action onComplete)
		{
			return null;
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x00009B62 File Offset: 0x00007D62
		private Sequence PlaySnitchRiseMove(int snitchIndex)
		{
			return null;
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x00009B65 File Offset: 0x00007D65
		private Sequence PlaySnitchHitMoveFromPosition(Vector3 targetPosition, int index, AItem targetItem)
		{
			return null;
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x00009B68 File Offset: 0x00007D68
		private Tween PlayRiseScale()
		{
			return null;
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x00009B6B File Offset: 0x00007D6B
		private Tween PlayHitScale(Vector3 targetPosition, int snitchIndex)
		{
			return null;
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x00009B6E File Offset: 0x00007D6E
		public void ToggleSnitchContainer(bool toggle)
		{
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x00009B70 File Offset: 0x00007D70
		public void SetSnitchEntryVisuals(int index)
		{
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x00009B72 File Offset: 0x00007D72
		private void PlaySnitchWingAnimation(int snitchIndex)
		{
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x00028CD8 File Offset: 0x00026ED8
		private ValueTuple<AnimationCurve, AnimationCurve> GetSnitchHitCurvesForPosition(Vector3 startPosition, Vector3 targetPosition)
		{
			return default(ValueTuple<AnimationCurve, AnimationCurve>);
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00009B74 File Offset: 0x00007D74
		public void SetSortingForIndex(int index)
		{
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x00009B76 File Offset: 0x00007D76
		private Tween PlaySitRiseMove(int index)
		{
			return null;
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x00009B79 File Offset: 0x00007D79
		private Tween PlaySitMove(Vector3 targetPosition)
		{
			return null;
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x00009B7C File Offset: 0x00007D7C
		private Tween PlaySitMovePath(Vector3 targetPosition, int snitchIndex)
		{
			return null;
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x00009B7F File Offset: 0x00007D7F
		private Tween PlayOutOfBottleHitPath(Vector3 targetPosition, BottleItem belongingBottle, int targetBottleRowIndex)
		{
			return null;
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x00009B82 File Offset: 0x00007D82
		private float GetDynamicDurationRequiredForSequence(Vector3 targetPosition, BottleItem belongingBottle, int targetBottleRowIndex)
		{
			return 0f;
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x00009B89 File Offset: 0x00007D89
		private Tween PlayOutOfBottleHitPathCatMullRom(Vector3 targetPosition, BottleItem belongingBottle)
		{
			return null;
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x00009B8C File Offset: 0x00007D8C
		private void PlaySitRiseClip(int index)
		{
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x00009B8E File Offset: 0x00007D8E
		public void OnRedSnitchPlaceTarget()
		{
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x00009B90 File Offset: 0x00007D90
		public void PlaySitAnimation()
		{
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x00009B92 File Offset: 0x00007D92
		public void SetInsideBottleColor()
		{
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x00009B94 File Offset: 0x00007D94
		public void SetOutsideBottleColor()
		{
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x00028CF0 File Offset: 0x00026EF0
		private ValueTuple<Vector3, Vector3> GetBezierControlPointsForPosition(Vector3 startPosition, Vector3 targetPosition, int startRowIndex, int targetRowIndex)
		{
			return default(ValueTuple<Vector3, Vector3>);
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x00009B96 File Offset: 0x00007D96
		public Tween PlayEntranceShakeRotation()
		{
			return null;
		}

		// Token: 0x04000F2D RID: 3885
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04000F2E RID: 3886
		[SerializeField]
		private GameObject _normalSnitch;

		// Token: 0x04000F2F RID: 3887
		[SerializeField]
		private GameObject _redSnitch;

		// Token: 0x04000F30 RID: 3888
		[SerializeField]
		private SnitchAnimationConfig _config;

		// Token: 0x04000F31 RID: 3889
		[SerializeField]
		private Transform _swayRootTransform;

		// Token: 0x04000F32 RID: 3890
		[SerializeField]
		private ParticleSystem _snitchHitFx;

		// Token: 0x04000F33 RID: 3891
		[SerializeField]
		private Transform _yellowSnitchWarpTransform;

		// Token: 0x04000F34 RID: 3892
		[SerializeField]
		private Transform _graySnitchWarpTransform;

		// Token: 0x04000F35 RID: 3893
		[SerializeField]
		private Animator _bodyAnimator;

		// Token: 0x04000F36 RID: 3894
		[SerializeField]
		private Animator _grayWingAnimator;

		// Token: 0x04000F37 RID: 3895
		[SerializeField]
		private Animator _yellowWingAnimator;

		// Token: 0x04000F38 RID: 3896
		[SerializeField]
		private SpriteRenderer _yellowSnitchFrontSprite;

		// Token: 0x04000F39 RID: 3897
		[SerializeField]
		private SpriteRenderer _yellowSnitchSidewaysSprite;

		// Token: 0x04000F3A RID: 3898
		[SerializeField]
		private SpriteRenderer _graySnitchFrontSprite;

		// Token: 0x04000F3B RID: 3899
		[SerializeField]
		private SpriteRenderer _graySnitchSidewaysSprite;

		// Token: 0x04000F3C RID: 3900
		[SerializeField]
		private GameObject _outOfBottleWings;

		// Token: 0x04000F3D RID: 3901
		[SerializeField]
		private ParticleSystem _trailFx;

		// Token: 0x04000F3E RID: 3902
		[SerializeField]
		private ParticleSystem _blurYellowFx;

		// Token: 0x04000F3F RID: 3903
		[SerializeField]
		private ParticleSystem _blurGrayFx;

		// Token: 0x04000F40 RID: 3904
		[SerializeField]
		private ParticleSystem _snitchEnterBlockerFx;

		// Token: 0x04000F41 RID: 3905
		[SerializeField]
		private SpriteRenderer _snitchGlow;

		// Token: 0x04000F42 RID: 3906
		private bool _inBackPhase;

		// Token: 0x04000F43 RID: 3907
		private float _phaseTimer;

		// Token: 0x04000F44 RID: 3908
		private Vector3 _cachedTargetPosition;

		// Token: 0x04000F45 RID: 3909
		private bool _swayEnabled;

		// Token: 0x04000F46 RID: 3910
		private bool _isSecondHitMotion;

		// Token: 0x04000F47 RID: 3911
		private bool _warpTowardsTargetEnabled;

		// Token: 0x04000F48 RID: 3912
		private float _warpVerticalElapsedTime;

		// Token: 0x04000F49 RID: 3913
		private bool _rotateTowardsDirectionEnabled;

		// Token: 0x04000F4A RID: 3914
		private float _noiseOffsetX;

		// Token: 0x04000F4B RID: 3915
		private float _noiseOffsetY;

		// Token: 0x04000F4C RID: 3916
		private float _noiseOffsetR;

		// Token: 0x04000F4D RID: 3917
		private float _randomSineOffset;

		// Token: 0x04000F4E RID: 3918
		private float _swayIntensity;

		// Token: 0x04000F4F RID: 3919
		private bool _swayRotationEnabled;

		// Token: 0x04000F50 RID: 3920
		private SnitchItemType _snitchType;
	}
}
