using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006D1 RID: 1745
	public class SkyJumpStepView : MonoBehaviour
	{
		// Token: 0x0600369D RID: 13981 RVA: 0x0001230A File Offset: 0x0001050A
		private void Start()
		{
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x0001230C File Offset: 0x0001050C
		private void Update()
		{
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x0001230E File Offset: 0x0001050E
		private void WaveUpdate()
		{
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x00012310 File Offset: 0x00010510
		private void PillowUpdate()
		{
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x00012312 File Offset: 0x00010512
		public void ApplyPush(float forceAmount, float duration)
		{
		}

		// Token: 0x060036A2 RID: 13986 RVA: 0x00012314 File Offset: 0x00010514
		public void ApplyPillowFaceSquish(float forceAmount)
		{
		}

		// Token: 0x060036A3 RID: 13987 RVA: 0x00012316 File Offset: 0x00010516
		public void StopWaveMovement()
		{
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x00012318 File Offset: 0x00010518
		public Sequence PlayStepFall()
		{
			return null;
		}

		// Token: 0x060036A5 RID: 13989 RVA: 0x0001231B File Offset: 0x0001051B
		public void MarkAsCurrentStep(int playerCount)
		{
		}

		// Token: 0x060036A6 RID: 13990 RVA: 0x0001231D File Offset: 0x0001051D
		public void MarkAsOtherStep()
		{
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x0001231F File Offset: 0x0001051F
		public void MarkAsFinalStep()
		{
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x00012321 File Offset: 0x00010521
		public void DisableToolbar()
		{
		}

		// Token: 0x04001E9E RID: 7838
		[SerializeField]
		private SkyJumpAnimationConfig _animationConfig;

		// Token: 0x04001E9F RID: 7839
		[SerializeField]
		private Transform _pillowFaceParent;

		// Token: 0x04001EA0 RID: 7840
		[SerializeField]
		private ToolbarButton _toolbarButton;

		// Token: 0x04001EA1 RID: 7841
		[SerializeField]
		private bool _disableAnimations;

		// Token: 0x04001EA2 RID: 7842
		private float _randomStartOffset;

		// Token: 0x04001EA3 RID: 7843
		private Vector3 _initialPosition;

		// Token: 0x04001EA4 RID: 7844
		private float _currentForce;

		// Token: 0x04001EA5 RID: 7845
		private float _smoothVelocity;

		// Token: 0x04001EA6 RID: 7846
		private bool _isFalling;

		// Token: 0x04001EA7 RID: 7847
		private float _currentAmplitude;

		// Token: 0x04001EA8 RID: 7848
		private float _currentFrequency;

		// Token: 0x04001EA9 RID: 7849
		private float _currentPillowForce;

		// Token: 0x04001EAA RID: 7850
		private float _pillowSmoothVelocity;

		// Token: 0x04001EAB RID: 7851
		private Vector3 _initialPillowPosition;

		// Token: 0x04001EAC RID: 7852
		private Vector3 _initialPillowScale;

		// Token: 0x04001EAD RID: 7853
		private Vector3 _pillowPositionSmoothVelocity;

		// Token: 0x04001EAE RID: 7854
		private Vector3 _pillowScaleSmoothVelocity;
	}
}
