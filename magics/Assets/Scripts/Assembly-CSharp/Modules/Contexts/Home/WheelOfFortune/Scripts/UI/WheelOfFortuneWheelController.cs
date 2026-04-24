using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004C4 RID: 1220
	public class WheelOfFortuneWheelController : MonoBehaviour
	{
		// Token: 0x06002310 RID: 8976 RVA: 0x0000BE47 File Offset: 0x0000A047
		public void Initialize(WheelOfFortuneStageViewModel stageViewModel)
		{
		}

		// Token: 0x06002311 RID: 8977 RVA: 0x0000BE49 File Offset: 0x0000A049
		public void Reset()
		{
		}

		// Token: 0x06002312 RID: 8978 RVA: 0x0000BE4B File Offset: 0x0000A04B
		private void Update()
		{
		}

		// Token: 0x06002313 RID: 8979 RVA: 0x0000BE4D File Offset: 0x0000A04D
		private void StartAnimation(int targetIndex, WheelOfFortuneSpinStrategy spinStrategy)
		{
		}

		// Token: 0x06002314 RID: 8980 RVA: 0x0000BE4F File Offset: 0x0000A04F
		private void SpinToSelectedIndex(int index, WheelOfFortuneSpinStrategy spinStrategy)
		{
		}

		// Token: 0x06002315 RID: 8981 RVA: 0x0000BE51 File Offset: 0x0000A051
		public Sequence StartSpin(int spinIndex, WheelOfFortuneSpinStrategy spinStrategy)
		{
			return null;
		}

		// Token: 0x06002316 RID: 8982 RVA: 0x0000BE54 File Offset: 0x0000A054
		private bool IsAnimating()
		{
			return false;
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x0000BE57 File Offset: 0x0000A057
		private void UpdateAcceleration()
		{
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x0000BE59 File Offset: 0x0000A059
		private void UpdateConstantVelocity()
		{
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x0000BE5B File Offset: 0x0000A05B
		private void UpdateDeceleration()
		{
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x0000BE5D File Offset: 0x0000A05D
		private void UpdateFinalStrategy()
		{
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x0000BE5F File Offset: 0x0000A05F
		private void StartLightBlinkEffect()
		{
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x0000BE61 File Offset: 0x0000A061
		private IEnumerator LightBlinkCoroutine()
		{
			return null;
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x0000BE64 File Offset: 0x0000A064
		private void UpdatePieceLights()
		{
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x0000BE66 File Offset: 0x0000A066
		private void TurnOnLights(int pieceIndex)
		{
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x0000BE68 File Offset: 0x0000A068
		private void TurnOffLights(int pieceIndex)
		{
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x0000BE6A File Offset: 0x0000A06A
		private void TurnOffAllLights()
		{
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x0000BE6C File Offset: 0x0000A06C
		private WheelOfFortuneWheelController.AnimationParameters CalculateAnimationParameters(int targetIndex, WheelOfFortuneSpinStrategy spinStrategy)
		{
			return null;
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x0000BE6F File Offset: 0x0000A06F
		private void SetRotation(float angleRadians)
		{
		}

		// Token: 0x040012BC RID: 4796
		[SerializeField]
		private Transform _transform;

		// Token: 0x040012BD RID: 4797
		[SerializeField]
		private List<StageLigths> _stageLigths;

		// Token: 0x040012BE RID: 4798
		[SerializeField]
		private WheelOfFortuneAnimationConfig _config;

		// Token: 0x040012BF RID: 4799
		private WheelOfFortuneWheelController.AnimationState currentState;

		// Token: 0x040012C0 RID: 4800
		private int _currentPieceIndex;

		// Token: 0x040012C1 RID: 4801
		private float phaseTimer;

		// Token: 0x040012C2 RID: 4802
		private float accumulatedAngle;

		// Token: 0x040012C3 RID: 4803
		private float currentAngle;

		// Token: 0x040012C4 RID: 4804
		private WheelOfFortuneWheelController.AnimationParameters parameters;

		// Token: 0x040012C5 RID: 4805
		private float finalStrategyStartAngle;

		// Token: 0x040012C6 RID: 4806
		private float finalStrategyTargetAngle;

		// Token: 0x040012C7 RID: 4807
		private bool isEffectPlayed;

		// Token: 0x040012C8 RID: 4808
		private int indexCount;

		// Token: 0x02000E9B RID: 3739
		private enum AnimationState
		{
			// Token: 0x040045C9 RID: 17865
			Idle,
			// Token: 0x040045CA RID: 17866
			Acceleration,
			// Token: 0x040045CB RID: 17867
			ConstantVelocity,
			// Token: 0x040045CC RID: 17868
			Deceleration,
			// Token: 0x040045CD RID: 17869
			FinalStrategy,
			// Token: 0x040045CE RID: 17870
			LightBlink
		}

		// Token: 0x02000E9C RID: 3740
		private class AnimationParameters
		{
			// Token: 0x040045CF RID: 17871
			public float totalAngle;

			// Token: 0x040045D0 RID: 17872
			public float omegaMax;

			// Token: 0x040045D1 RID: 17873
			public float alpha1;

			// Token: 0x040045D2 RID: 17874
			public float alpha3;

			// Token: 0x040045D3 RID: 17875
			public float accelerationAngle;

			// Token: 0x040045D4 RID: 17876
			public float decelerationAngle;

			// Token: 0x040045D5 RID: 17877
			public float offsetAngle;

			// Token: 0x040045D6 RID: 17878
			public WheelOfFortuneSpinStrategy strategy;
		}
	}
}
