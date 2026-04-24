using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Application.Loading.Scripts
{
	// Token: 0x02000BA7 RID: 2983
	public class LoadingCircleManager : MonoBehaviour
	{
		// Token: 0x06006699 RID: 26265 RVA: 0x000212C6 File Offset: 0x0001F4C6
		private void Awake()
		{
		}

		// Token: 0x0600669A RID: 26266 RVA: 0x000212C8 File Offset: 0x0001F4C8
		private void OnDestroy()
		{
		}

		// Token: 0x0600669B RID: 26267 RVA: 0x000212CA File Offset: 0x0001F4CA
		private void StartAnimation()
		{
		}

		// Token: 0x0600669C RID: 26268 RVA: 0x000212CC File Offset: 0x0001F4CC
		private void StopAnimation()
		{
		}

		// Token: 0x04003B74 RID: 15220
		[SerializeField]
		private LoadingAnimationConfig loadingAnimationConfig;

		// Token: 0x04003B75 RID: 15221
		[SerializeField]
		private GameObject loadingCircleSprite;

		// Token: 0x04003B76 RID: 15222
		private Tween rotationTween;
	}
}
