using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Loading.Scripts
{
	// Token: 0x02000BA8 RID: 2984
	public class NoInternetConnectionTextManager : MonoBehaviour
	{
		// Token: 0x0600669E RID: 26270 RVA: 0x000212D6 File Offset: 0x0001F4D6
		private void Awake()
		{
		}

		// Token: 0x0600669F RID: 26271 RVA: 0x000212D8 File Offset: 0x0001F4D8
		private void OnDestroy()
		{
		}

		// Token: 0x060066A0 RID: 26272 RVA: 0x000212DA File Offset: 0x0001F4DA
		private void CancelAnimations()
		{
		}

		// Token: 0x060066A1 RID: 26273 RVA: 0x000212DC File Offset: 0x0001F4DC
		private void StartAnimation()
		{
		}

		// Token: 0x04003B77 RID: 15223
		[SerializeField]
		private LoadingAnimationConfig loadingAnimationConfig;

		// Token: 0x04003B78 RID: 15224
		[SerializeField]
		private TextMeshPro noInternetText;

		// Token: 0x04003B79 RID: 15225
		[SerializeField]
		private Transform initialPositionTransform;

		// Token: 0x04003B7A RID: 15226
		[SerializeField]
		private Transform finalPositionTransform;

		// Token: 0x04003B7B RID: 15227
		private bool isAnimationPlaying;

		// Token: 0x04003B7C RID: 15228
		private Sequence _sequence;
	}
}
