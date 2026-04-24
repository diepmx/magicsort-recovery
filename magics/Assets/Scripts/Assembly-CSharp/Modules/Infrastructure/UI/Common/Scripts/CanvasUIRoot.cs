using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts
{
	// Token: 0x02000155 RID: 341
	public class CanvasUIRoot : MonoBehaviour, IUIRoot
	{
		// Token: 0x0600081A RID: 2074 RVA: 0x00003E01 File Offset: 0x00002001
		public void Show()
		{
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00003E03 File Offset: 0x00002003
		public void Hide()
		{
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00003E05 File Offset: 0x00002005
		public void Initialize()
		{
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00003E07 File Offset: 0x00002007
		public void Dispose()
		{
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00003E09 File Offset: 0x00002009
		public void SetInnerAndOuterOrtho(float ortho)
		{
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00003E0B File Offset: 0x0000200B
		public void SetOrthographicSize(float size)
		{
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00027B74 File Offset: 0x00025D74
		public Vector2 GetInnerByReferenceScaleRatio()
		{
			return default(Vector2);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00027B8C File Offset: 0x00025D8C
		public Vector2 GetOuterInnerScaleRatio()
		{
			return default(Vector2);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00003E0D File Offset: 0x0000200D
		public bool IsSmallScreen()
		{
			return false;
		}
	}
}
