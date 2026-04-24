using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x020009A5 RID: 2469
	public class SetStageTextView : MonoBehaviour
	{
		// Token: 0x060052F6 RID: 21238 RVA: 0x0001B0A0 File Offset: 0x000192A0
		public void Awake()
		{
		}

		// Token: 0x04002FBF RID: 12223
		[SerializeField]
		private TextMeshPro _stageText;

		// Token: 0x04002FC0 RID: 12224
		[SerializeField]
		private int _stageNumber;
	}
}
