using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.Store.Scripts;
using UnityEngine;

namespace Modules.Contexts.Application.Loading.Scripts
{
	// Token: 0x02000BA6 RID: 2982
	public class LoadingCatAnimationManager : MonoBehaviour
	{
		// Token: 0x06006693 RID: 26259 RVA: 0x000212B3 File Offset: 0x0001F4B3
		private void Awake()
		{
		}

		// Token: 0x06006694 RID: 26260 RVA: 0x000212B5 File Offset: 0x0001F4B5
		private Animator ActiveCatLoadingGameObject()
		{
			return null;
		}

		// Token: 0x06006695 RID: 26261 RVA: 0x000212B8 File Offset: 0x0001F4B8
		[Button]
		private void StartAnimation()
		{
		}

		// Token: 0x06006696 RID: 26262 RVA: 0x000212BA File Offset: 0x0001F4BA
		[Button]
		private void StopAnimation()
		{
		}

		// Token: 0x06006697 RID: 26263 RVA: 0x000212BC File Offset: 0x0001F4BC
		private void OnDestroy()
		{
		}

		// Token: 0x04003B6D RID: 15213
		[SerializeField]
		private Animator _catLoadingAnimator;

		// Token: 0x04003B6E RID: 15214
		[SerializeField]
		private Animator _newCatLoadingAnimator;

		// Token: 0x04003B6F RID: 15215
		[SerializeField]
		private SpriteRenderer _backGround;

		// Token: 0x04003B70 RID: 15216
		[SerializeField]
		private Transform _scaleTransform;

		// Token: 0x04003B71 RID: 15217
		private Tween _scaleTween;

		// Token: 0x04003B72 RID: 15218
		private Tween _alphaTween;

		// Token: 0x04003B73 RID: 15219
		private StoreModelService _storeModelService;
	}
}
