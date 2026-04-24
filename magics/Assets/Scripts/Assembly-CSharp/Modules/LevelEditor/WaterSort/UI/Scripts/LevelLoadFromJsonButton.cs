using System;
using TMPro;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.UI.Scripts
{
	// Token: 0x02000044 RID: 68
	public class LevelLoadFromJsonButton : MonoBehaviour
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00002658 File Offset: 0x00000858
		public string TestJson
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000265B File Offset: 0x0000085B
		public void OnClick()
		{
		}

		// Token: 0x0400016D RID: 365
		[SerializeField]
		private TMP_InputField _testJsonInputField;
	}
}
