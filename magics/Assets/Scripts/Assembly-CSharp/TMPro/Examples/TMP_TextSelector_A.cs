using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TMPro.Examples
{
	// Token: 0x0200002B RID: 43
	public class TMP_TextSelector_A : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x0000234B File Offset: 0x0000054B
		private void Awake()
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000234D File Offset: 0x0000054D
		private void LateUpdate()
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000234F File Offset: 0x0000054F
		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002351 File Offset: 0x00000551
		public void OnPointerExit(PointerEventData eventData)
		{
		}

		// Token: 0x040000E3 RID: 227
		private TextMeshPro m_TextMeshPro;

		// Token: 0x040000E4 RID: 228
		private Camera m_Camera;

		// Token: 0x040000E5 RID: 229
		private bool m_isHoveringObject;

		// Token: 0x040000E6 RID: 230
		private int m_selectedLink;

		// Token: 0x040000E7 RID: 231
		private int m_lastCharIndex;

		// Token: 0x040000E8 RID: 232
		private int m_lastWordIndex;
	}
}
