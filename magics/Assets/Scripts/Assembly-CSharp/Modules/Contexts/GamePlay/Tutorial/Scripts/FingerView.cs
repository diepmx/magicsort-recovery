using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Tutorial.Scripts
{
	// Token: 0x02000328 RID: 808
	public class FingerView : MonoBehaviour
	{
		// Token: 0x06000F43 RID: 3907 RVA: 0x000058C2 File Offset: 0x00003AC2
		public void Hide()
		{
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x000058C4 File Offset: 0x00003AC4
		public void PlaySpawnAndClickAnimation(Vector3 position)
		{
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x000058C6 File Offset: 0x00003AC6
		public void OnDestroy()
		{
		}

		// Token: 0x04000857 RID: 2135
		private Tween _tween;

		// Token: 0x04000858 RID: 2136
		[SerializeField]
		private Vector3 _fingerViewOffset;
	}
}
