using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Application.Loading.Scripts
{
	// Token: 0x02000BA5 RID: 2981
	[CreateAssetMenu(fileName = "LoadingAnimationConfig", menuName = "Configs/LoadingAnimationConfig", order = 0)]
	public class LoadingAnimationConfig : ScriptableObject
	{
		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x0600668F RID: 26255 RVA: 0x000212A4 File Offset: 0x0001F4A4
		public float RotationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x06006690 RID: 26256 RVA: 0x0002AABC File Offset: 0x00028CBC
		public Vector3 RotationAxis
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x06006691 RID: 26257 RVA: 0x0002AAD4 File Offset: 0x00028CD4
		public Ease RotationEase
		{
			get
			{
				return Ease.Unset;
			}
		}

		// Token: 0x04003B65 RID: 15205
		[SerializeField]
		private float rotationDuration;

		// Token: 0x04003B66 RID: 15206
		[SerializeField]
		private Vector3 rotationAxis;

		// Token: 0x04003B67 RID: 15207
		[SerializeField]
		private Ease rotationEase;

		// Token: 0x04003B68 RID: 15208
		[SerializeField]
		public float NoInternetMoveDuration;

		// Token: 0x04003B69 RID: 15209
		[SerializeField]
		public float NoInternetFadeInDuration;

		// Token: 0x04003B6A RID: 15210
		[SerializeField]
		public float NoInternetFadeOutDuration;

		// Token: 0x04003B6B RID: 15211
		[SerializeField]
		public float NoInternetIdleDuration;

		// Token: 0x04003B6C RID: 15212
		[SerializeField]
		public AnimationCurve NoInternetMoveCurve;
	}
}
