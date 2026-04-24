using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000027 RID: 39
	public class TMP_ExampleScript_01 : MonoBehaviour
	{
		// Token: 0x06000097 RID: 151 RVA: 0x00002311 File Offset: 0x00000511
		private void Awake()
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002313 File Offset: 0x00000513
		private void Update()
		{
		}

		// Token: 0x040000D2 RID: 210
		public TMP_ExampleScript_01.objectType ObjectType;

		// Token: 0x040000D3 RID: 211
		public bool isStatic;

		// Token: 0x040000D4 RID: 212
		private TMP_Text m_text;

		// Token: 0x040000D5 RID: 213
		private const string k_label = "The count is <#0080ff>{0}</color>";

		// Token: 0x040000D6 RID: 214
		private int count;

		// Token: 0x02000D32 RID: 3378
		public enum objectType
		{
			// Token: 0x040040CE RID: 16590
			TextMeshPro,
			// Token: 0x040040CF RID: 16591
			TextMeshProUGUI
		}
	}
}
