using System;
using System.Collections;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.UI.Scripts
{
	// Token: 0x02000040 RID: 64
	public class CursorViewController : MonoBehaviour
	{
		// Token: 0x06000150 RID: 336 RVA: 0x0000261C File Offset: 0x0000081C
		private void Start()
		{
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000261E File Offset: 0x0000081E
		public void OnClick()
		{
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00002620 File Offset: 0x00000820
		private IEnumerator ShowLoadDialogCoroutine()
		{
			return null;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00002623 File Offset: 0x00000823
		private void OnFilesSelected(string[] filePaths)
		{
		}

		// Token: 0x04000169 RID: 361
		[SerializeField]
		private Texture2D cursorTexture;
	}
}
