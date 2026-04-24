using System;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.Common.Scripts.DoTweenHelper;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x0200096E RID: 2414
	public class JourneyProgressBarController : MonoBehaviour
	{
		// Token: 0x06005065 RID: 20581 RVA: 0x0001A2BE File Offset: 0x000184BE
		public void SetFirstElementPosition(Vector3 position, Vector3 size)
		{
		}

		// Token: 0x06005066 RID: 20582 RVA: 0x0001A2C0 File Offset: 0x000184C0
		[Button]
		public void Reset()
		{
		}

		// Token: 0x06005067 RID: 20583 RVA: 0x0001A2C2 File Offset: 0x000184C2
		public void SetProgressBarPosition(Vector3 position)
		{
		}

		// Token: 0x06005068 RID: 20584 RVA: 0x0001A2C4 File Offset: 0x000184C4
		[Button]
		public Tween SetProgressBarPositionTween(Vector3 position)
		{
			return null;
		}

		// Token: 0x06005069 RID: 20585 RVA: 0x0001A2C7 File Offset: 0x000184C7
		public float GetCurrentYPos()
		{
			return 0f;
		}

		// Token: 0x0600506A RID: 20586 RVA: 0x0001A2CE File Offset: 0x000184CE
		public float GetInnerProgressBarTopYPosition()
		{
			return 0f;
		}

		// Token: 0x04002E50 RID: 11856
		[SerializeField]
		private SpriteRenderer _innerProgressBarSpriteRenderer;

		// Token: 0x04002E51 RID: 11857
		[SerializeField]
		private SpriteRenderer _innerProgressBarTopSpriteRenderer;

		// Token: 0x04002E52 RID: 11858
		[SerializeField]
		private float _innerProgressBarInitialPositionBuffer;

		// Token: 0x04002E53 RID: 11859
		[SerializeField]
		private FloatOptions _progressBarSizeYOptions;

		// Token: 0x04002E54 RID: 11860
		[SerializeField]
		private FloatOptions _progressBarTopMoveYOptions;

		// Token: 0x04002E55 RID: 11861
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x04002E56 RID: 11862
		private float _startYPos;
	}
}
