using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItemParts.Scripts.WaterLine;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Infrastructure.DI;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS.Regular
{
	// Token: 0x02000339 RID: 825
	public class SelectionSuccessAnimation : IFrameUpdate
	{
		// Token: 0x06000FB9 RID: 4025 RVA: 0x00005A73 File Offset: 0x00003C73
		public SelectionSuccessAnimation(BottleCollection bottleCollection, BottleItem originBottle, BottleItem targetBottle, SelectionResult selectionResult, Action onComplete, Vector3 originBottleInitialPosition, Selection selection)
		{
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x00005A7B File Offset: 0x00003C7B
		public void StartAnimation()
		{
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00005A7D File Offset: 0x00003C7D
		public void FrameUpdate(float elapsedSeconds)
		{
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x00005A7F File Offset: 0x00003C7F
		private bool PlayStartingAnimation()
		{
			return false;
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x00005A82 File Offset: 0x00003C82
		private bool PlayBottleTowardAnimation()
		{
			return false;
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x00005A85 File Offset: 0x00003C85
		private bool PlayBottlePourAnimation()
		{
			return false;
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00005A88 File Offset: 0x00003C88
		private bool PlayWaterPourAnimation()
		{
			return false;
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x00005A8B File Offset: 0x00003C8B
		private bool PlayEndingAnimation()
		{
			return false;
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x00005A8E File Offset: 0x00003C8E
		private bool IsLeftSide(BottleItem bottle1, BottleItem bottle2)
		{
			return false;
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00005A91 File Offset: 0x00003C91
		private float GetDistanceToTarget(BottleItem bottle1, BottleItem bottle2, Vector3 originBottleTopPosition, float rotation, float riseHeight)
		{
			return 0f;
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00005A98 File Offset: 0x00003C98
		private void Deinitialize()
		{
		}

		// Token: 0x0400089D RID: 2205
		private readonly SelectionSuccessAnimation.AnimationData _animationData1;

		// Token: 0x0400089E RID: 2206
		private readonly SelectionSuccessAnimation.AnimationData _animationData2;

		// Token: 0x0400089F RID: 2207
		private readonly SelectionSuccessAnimation.AnimationData _animationData3;

		// Token: 0x040008A0 RID: 2208
		private readonly SelectionSuccessAnimation.AnimationData _animationData4;

		// Token: 0x040008A1 RID: 2209
		private readonly SelectionSuccessAnimation.AnimationData _animationData5;

		// Token: 0x040008A2 RID: 2210
		private readonly SelectionSuccessAnimation.AnimationData _serialAnimationData;

		// Token: 0x040008A3 RID: 2211
		private readonly Action _onComplete;

		// Token: 0x040008A4 RID: 2212
		private readonly OptimizedGameObject _boardParentGo;

		// Token: 0x040008A5 RID: 2213
		private readonly OptimizedGameObject _originBottleParentGo;

		// Token: 0x040008A6 RID: 2214
		private readonly BottleItem _originBottle;

		// Token: 0x040008A7 RID: 2215
		private readonly WaterItem _originWater;

		// Token: 0x040008A8 RID: 2216
		private readonly WaterLineStartView _originBottleWaterLineStartView;

		// Token: 0x040008A9 RID: 2217
		private readonly BottleItem _targetBottle;

		// Token: 0x040008AA RID: 2218
		private readonly WaterLineItemPart _waterLineItemPart;

		// Token: 0x040008AB RID: 2219
		private readonly ColorAndColorId _originWaterColor;

		// Token: 0x040008AC RID: 2220
		private readonly bool _isLeft;

		// Token: 0x040008AD RID: 2221
		private readonly Vector3 _originBottleParentInitialPosition;

		// Token: 0x040008AE RID: 2222
		private readonly int _originWaterHeight;

		// Token: 0x040008AF RID: 2223
		private readonly int _originWaterHeightPourable;

		// Token: 0x040008B0 RID: 2224
		private readonly Vector3 _originBottleParentTowardPositionFrom;

		// Token: 0x040008B1 RID: 2225
		private readonly Vector3 _originBottleParentTowardPositionTo;

		// Token: 0x040008B2 RID: 2226
		private readonly float _originBottleParentTowardRotationFrom;

		// Token: 0x040008B3 RID: 2227
		private readonly float _originBottleParentTowardRotationTo;

		// Token: 0x040008B4 RID: 2228
		private readonly float _originBottleParentTowardDuration;

		// Token: 0x040008B5 RID: 2229
		private readonly AnimationCurve _originBottleParentTowardMoveCurve;

		// Token: 0x040008B6 RID: 2230
		private readonly Vector3 _originBottleParentPourPositionFrom;

		// Token: 0x040008B7 RID: 2231
		private readonly Vector3 _originBottleParentPourPositionTo;

		// Token: 0x040008B8 RID: 2232
		private readonly float _originBottleParentPourRotationFrom;

		// Token: 0x040008B9 RID: 2233
		private readonly float _originBottleParentPourRotationTo;

		// Token: 0x040008BA RID: 2234
		private readonly float _originBottleParentPourDuration;

		// Token: 0x040008BB RID: 2235
		private readonly AnimationCurve _originBottleParentPourMoveCurve;

		// Token: 0x040008BC RID: 2236
		private readonly AnimationCurve _originBottleParentPourRotationCurve;

		// Token: 0x040008BD RID: 2237
		private readonly Vector3 _originBottleParentBackwardPositionFrom;

		// Token: 0x040008BE RID: 2238
		private readonly Vector3 _originBottleParentBackwardPositionTo;

		// Token: 0x040008BF RID: 2239
		private readonly float _originBottleParentBackwardRotationFrom;

		// Token: 0x040008C0 RID: 2240
		private readonly float _originBottleParentBackwardRotationTo;

		// Token: 0x040008C1 RID: 2241
		private readonly float _originBottleParentBackwardDuration;

		// Token: 0x040008C2 RID: 2242
		private readonly AnimationCurve _originBottleParentBackwardMoveCurve;

		// Token: 0x040008C3 RID: 2243
		private readonly AnimationCurve _originBottleParentBackwardRotationCurve;

		// Token: 0x040008C4 RID: 2244
		private readonly float _waterLineDuration;

		// Token: 0x040008C5 RID: 2245
		private readonly float _waterLineMoveDistance;

		// Token: 0x040008C6 RID: 2246
		private readonly float _waterLineDropDuration;

		// Token: 0x040008C7 RID: 2247
		private readonly float _waterFillAt;

		// Token: 0x040008C8 RID: 2248
		private readonly int _targetWaterHeightOld;

		// Token: 0x040008C9 RID: 2249
		private readonly int _targetWaterHeightNew;

		// Token: 0x040008CA RID: 2250
		private bool _shouldPlayAnimation;

		// Token: 0x040008CB RID: 2251
		private bool _followOriginBottle;

		// Token: 0x040008CC RID: 2252
		private Selection _selection;

		// Token: 0x02000DD4 RID: 3540
		private class AnimationData
		{
			// Token: 0x06007B03 RID: 31491 RVA: 0x000252B3 File Offset: 0x000234B3
			public AnimationData(int endCounter)
			{
			}

			// Token: 0x04004338 RID: 17208
			public int EndCounter;

			// Token: 0x04004339 RID: 17209
			public int Step;

			// Token: 0x0400433A RID: 17210
			public float Elapsed;
		}
	}
}
