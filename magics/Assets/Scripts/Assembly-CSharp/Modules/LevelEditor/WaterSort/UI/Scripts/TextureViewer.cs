using System;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.LevelEditor.WaterSort.UI.Scripts
{
	// Token: 0x02000049 RID: 73
	public class TextureViewer : MonoBehaviour
	{
		// Token: 0x06000172 RID: 370 RVA: 0x00002697 File Offset: 0x00000897
		public void LoadTextureByPath(Texture2D texture2d)
		{
		}

		// Token: 0x0400016E RID: 366
		[SerializeField]
		private Image _image;

		// Token: 0x0400016F RID: 367
		public Texture2D Texture2D;
	}
}
