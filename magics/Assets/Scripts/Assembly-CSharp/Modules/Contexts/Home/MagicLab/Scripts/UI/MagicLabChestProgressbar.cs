using System;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x0200092D RID: 2349
	public class MagicLabChestProgressbar : MonoBehaviour
	{
		// Token: 0x06004E52 RID: 20050 RVA: 0x00019913 File Offset: 0x00017B13
		[Button]
		public void Initialize(int currentProgress)
		{
		}

		// Token: 0x04002D02 RID: 11522
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04002D03 RID: 11523
		[SerializeField]
		private float _step1Width;

		// Token: 0x04002D04 RID: 11524
		[SerializeField]
		private float _step2Width;

		// Token: 0x04002D05 RID: 11525
		[SerializeField]
		private float _step3Width;

		// Token: 0x04002D06 RID: 11526
		[SerializeField]
		private float _step4Width;

		// Token: 0x04002D07 RID: 11527
		[SerializeField]
		private float _step5Width;
	}
}
