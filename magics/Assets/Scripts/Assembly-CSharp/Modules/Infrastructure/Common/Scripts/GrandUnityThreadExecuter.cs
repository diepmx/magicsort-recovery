using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001B4 RID: 436
	public class GrandUnityThreadExecuter : MonoBehaviour
	{
		// Token: 0x06000AAE RID: 2734 RVA: 0x0000458F File Offset: 0x0000278F
		public static void RunOnMainThread(Action action)
		{
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00004591 File Offset: 0x00002791
		private void Update()
		{
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00004593 File Offset: 0x00002793
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Initialize()
		{
		}

		// Token: 0x0400059C RID: 1436
		private static readonly Queue<Action> executionQueue;

		// Token: 0x0400059D RID: 1437
		private static GrandUnityThreadExecuter instance;
	}
}
