using System;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x0200031A RID: 794
	public class AreYouSureCatView : MonoBehaviour
	{
		// Token: 0x06000EFB RID: 3835 RVA: 0x000057D5 File Offset: 0x000039D5
		[Button]
		public void PlayAnimation()
		{
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x000057D7 File Offset: 0x000039D7
		public void Toggle(bool toggle)
		{
		}

		// Token: 0x0400081B RID: 2075
		[SerializeField]
		private Animation _catAnimation;

		// Token: 0x0400081C RID: 2076
		[SerializeField]
		private string _areYouSureCatEntranceAnimationKey;

		// Token: 0x0400081D RID: 2077
		[SerializeField]
		private string _areYouSureCatLoopedAnimationKey;
	}
}
