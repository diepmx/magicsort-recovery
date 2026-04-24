using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Player.Scripts
{
	// Token: 0x02000B96 RID: 2966
	public class LevelTextView : MonoBehaviour
	{
		// Token: 0x0600659B RID: 26011 RVA: 0x00020DC7 File Offset: 0x0001EFC7
		private void Awake()
		{
		}

		// Token: 0x0600659C RID: 26012 RVA: 0x00020DC9 File Offset: 0x0001EFC9
		private void OnDestroy()
		{
		}

		// Token: 0x0600659D RID: 26013 RVA: 0x00020DCB File Offset: 0x0001EFCB
		private void UpdateLevelText()
		{
		}

		// Token: 0x04003B10 RID: 15120
		[SerializeField]
		private TextMeshPro levelText;

		// Token: 0x04003B11 RID: 15121
		[SerializeField]
		private string prefix;

		// Token: 0x04003B12 RID: 15122
		[SerializeField]
		private string appendix;

		// Token: 0x04003B13 RID: 15123
		[SerializeField]
		private int _adjustment;
	}
}
