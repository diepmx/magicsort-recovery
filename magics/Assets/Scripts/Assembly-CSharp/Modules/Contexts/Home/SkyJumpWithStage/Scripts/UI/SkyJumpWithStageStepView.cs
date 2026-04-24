using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x0200069A RID: 1690
	public class SkyJumpWithStageStepView : MonoBehaviour
	{
		// Token: 0x060033C3 RID: 13251 RVA: 0x000112A5 File Offset: 0x0000F4A5
		private void Start()
		{
		}

		// Token: 0x060033C4 RID: 13252 RVA: 0x000112A7 File Offset: 0x0000F4A7
		private void Update()
		{
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x000112A9 File Offset: 0x0000F4A9
		private void WaveUpdate()
		{
		}

		// Token: 0x060033C6 RID: 13254 RVA: 0x000112AB File Offset: 0x0000F4AB
		private void PillowUpdate()
		{
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x000112AD File Offset: 0x0000F4AD
		public void ApplyPush(float forceAmount, float duration)
		{
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x000112AF File Offset: 0x0000F4AF
		public void ApplyPillowFaceSquish(float forceAmount)
		{
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x000112B1 File Offset: 0x0000F4B1
		public void StopWaveMovement()
		{
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x000112B3 File Offset: 0x0000F4B3
		public Sequence PlayStepFall()
		{
			return null;
		}

		// Token: 0x060033CB RID: 13259 RVA: 0x000112B6 File Offset: 0x0000F4B6
		public void MarkAsCurrentStep(int playerCount)
		{
		}

		// Token: 0x060033CC RID: 13260 RVA: 0x000112B8 File Offset: 0x0000F4B8
		public void MarkAsOtherStep()
		{
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x000112BA File Offset: 0x0000F4BA
		public void MarkAsFinalStep()
		{
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x000112BC File Offset: 0x0000F4BC
		public void DisableToolbar()
		{
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x000112BE File Offset: 0x0000F4BE
		private void MarkAsNextStageStep()
		{
		}

		// Token: 0x04001D29 RID: 7465
		[SerializeField]
		private SkyJumpWithStageAnimationConfig _animationConfig;

		// Token: 0x04001D2A RID: 7466
		[SerializeField]
		private Transform _pillowFaceParent;

		// Token: 0x04001D2B RID: 7467
		[SerializeField]
		private ToolbarButton _toolbarButton;

		// Token: 0x04001D2C RID: 7468
		[SerializeField]
		private bool _disableAnimations;

		// Token: 0x04001D2D RID: 7469
		[SerializeField]
		private bool _isNextStageStep;

		// Token: 0x04001D2E RID: 7470
		private float _randomStartOffset;

		// Token: 0x04001D2F RID: 7471
		private Vector3 _initialPosition;

		// Token: 0x04001D30 RID: 7472
		private float _currentForce;

		// Token: 0x04001D31 RID: 7473
		private float _smoothVelocity;

		// Token: 0x04001D32 RID: 7474
		private bool _isFalling;

		// Token: 0x04001D33 RID: 7475
		private float _currentAmplitude;

		// Token: 0x04001D34 RID: 7476
		private float _currentFrequency;

		// Token: 0x04001D35 RID: 7477
		private float _currentPillowForce;

		// Token: 0x04001D36 RID: 7478
		private float _pillowSmoothVelocity;

		// Token: 0x04001D37 RID: 7479
		private Vector3 _initialPillowPosition;

		// Token: 0x04001D38 RID: 7480
		private Vector3 _initialPillowScale;

		// Token: 0x04001D39 RID: 7481
		private Vector3 _pillowPositionSmoothVelocity;

		// Token: 0x04001D3A RID: 7482
		private Vector3 _pillowScaleSmoothVelocity;
	}
}
