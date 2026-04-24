using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Loading.Scripts
{
	// Token: 0x02000BA4 RID: 2980
	public class CustomWarningTextManager : MonoBehaviour
	{
		// Token: 0x06006689 RID: 26249 RVA: 0x00021292 File Offset: 0x0001F492
		private void Awake()
		{
		}

		// Token: 0x0600668A RID: 26250 RVA: 0x00021294 File Offset: 0x0001F494
		private void OnDestroy()
		{
		}

		// Token: 0x0600668B RID: 26251 RVA: 0x00021296 File Offset: 0x0001F496
		private void CancelAnimations()
		{
		}

		// Token: 0x0600668C RID: 26252 RVA: 0x00021298 File Offset: 0x0001F498
		private void StartAnimation(string message, Vector3 position)
		{
		}

		// Token: 0x04003B5E RID: 15198
		[SerializeField]
		private LoadingAnimationConfig _loadingAnimationConfig;

		// Token: 0x04003B5F RID: 15199
		[SerializeField]
		private TextMeshPro _customText;

		// Token: 0x04003B60 RID: 15200
		[SerializeField]
		private Transform _initialPositionTransform;

		// Token: 0x04003B61 RID: 15201
		[SerializeField]
		private Transform _finalPositionTransform;

		// Token: 0x04003B62 RID: 15202
		private float _positionDifference;

		// Token: 0x04003B63 RID: 15203
		private bool isAnimationPlaying;

		// Token: 0x04003B64 RID: 15204
		private Sequence _sequence;
	}
}
