using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x0200092B RID: 2347
	public class MagicLabBottleView : MonoBehaviour
	{
		// Token: 0x06004E43 RID: 20035 RVA: 0x000198E9 File Offset: 0x00017AE9
		private void Awake()
		{
		}

		// Token: 0x06004E44 RID: 20036 RVA: 0x000198EB File Offset: 0x00017AEB
		public void PlayBottleCapOpen()
		{
		}

		// Token: 0x06004E45 RID: 20037 RVA: 0x000198ED File Offset: 0x00017AED
		public void PlayBottlePourAnimation(int index)
		{
		}

		// Token: 0x06004E46 RID: 20038 RVA: 0x000198EF File Offset: 0x00017AEF
		public void OpenCap()
		{
		}

		// Token: 0x06004E47 RID: 20039 RVA: 0x000198F1 File Offset: 0x00017AF1
		public void CloseCap()
		{
		}

		// Token: 0x06004E48 RID: 20040 RVA: 0x000198F3 File Offset: 0x00017AF3
		public void SetWaterRandomOffsetTime()
		{
		}

		// Token: 0x06004E49 RID: 20041 RVA: 0x000198F5 File Offset: 0x00017AF5
		public void ResetBottle()
		{
		}

		// Token: 0x04002CF6 RID: 11510
		[SerializeField]
		private SpriteRenderer _bottleCap;

		// Token: 0x04002CF7 RID: 11511
		[SerializeField]
		private SpriteRenderer _waterTop;

		// Token: 0x04002CF8 RID: 11512
		[SerializeField]
		private Animation _animation;

		// Token: 0x04002CF9 RID: 11513
		private static readonly int TimeOffset;

		// Token: 0x04002CFA RID: 11514
		private Vector3 _initialPosition;
	}
}
