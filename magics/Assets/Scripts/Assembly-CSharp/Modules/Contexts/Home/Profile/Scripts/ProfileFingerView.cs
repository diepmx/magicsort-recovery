using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.Tutorial.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Profile.Scripts
{
	// Token: 0x02000743 RID: 1859
	public class ProfileFingerView : MonoBehaviour
	{
		// Token: 0x06003A45 RID: 14917 RVA: 0x0001336B File Offset: 0x0001156B
		public void Awake()
		{
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x0001336D File Offset: 0x0001156D
		public void OnDestroy()
		{
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x0001336F File Offset: 0x0001156F
		private void UpdateView()
		{
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x00013371 File Offset: 0x00011571
		private void ShowDelayed()
		{
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x00013373 File Offset: 0x00011573
		private void Show()
		{
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x00013375 File Offset: 0x00011575
		private void Hide()
		{
		}

		// Token: 0x04002173 RID: 8563
		[SerializeField]
		private FingerView _fingerView;

		// Token: 0x04002174 RID: 8564
		private Tween _animationTween;
	}
}
