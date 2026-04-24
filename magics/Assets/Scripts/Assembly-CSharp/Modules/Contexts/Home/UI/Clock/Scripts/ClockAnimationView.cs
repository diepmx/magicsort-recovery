using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Clock.Scripts
{
	// Token: 0x02000716 RID: 1814
	public class ClockAnimationView : MonoBehaviour
	{
		// Token: 0x06003901 RID: 14593 RVA: 0x00012DEC File Offset: 0x00010FEC
		private void OnEnable()
		{
		}

		// Token: 0x06003902 RID: 14594 RVA: 0x00012DEE File Offset: 0x00010FEE
		private void OnDisable()
		{
		}

		// Token: 0x06003903 RID: 14595 RVA: 0x00012DF0 File Offset: 0x00010FF0
		private void UpdateView()
		{
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x00012DF2 File Offset: 0x00010FF2
		public void Stop()
		{
		}

		// Token: 0x06003905 RID: 14597 RVA: 0x00012DF4 File Offset: 0x00010FF4
		public void Play()
		{
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x00012DF6 File Offset: 0x00010FF6
		private void StartAnimation()
		{
		}

		// Token: 0x06003907 RID: 14599 RVA: 0x00012DF8 File Offset: 0x00010FF8
		private void StopAnimation()
		{
		}

		// Token: 0x04002074 RID: 8308
		[SerializeField]
		private Transform hourHandContainer;

		// Token: 0x04002075 RID: 8309
		[SerializeField]
		private ClockAnimationConfig clockAnimationConfig;

		// Token: 0x04002076 RID: 8310
		[SerializeField]
		private bool _shouldAnimationAutoStart;

		// Token: 0x04002077 RID: 8311
		private Vector3 _initialRotation;

		// Token: 0x04002078 RID: 8312
		private Tween _rotationTween;

		// Token: 0x04002079 RID: 8313
		private bool _isAnimationPlaying;

		// Token: 0x0400207A RID: 8314
		private bool _isEnabled;

		// Token: 0x0400207B RID: 8315
		private bool _isAnimationRequested;
	}
}
