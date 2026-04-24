using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TMPro.Examples
{
	// Token: 0x0200002C RID: 44
	public class TMP_TextSelector_B : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IPointerUpHandler
	{
		// Token: 0x060000AD RID: 173 RVA: 0x0000235B File Offset: 0x0000055B
		private void Awake()
		{
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000235D File Offset: 0x0000055D
		private void OnEnable()
		{
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000235F File Offset: 0x0000055F
		private void OnDisable()
		{
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002361 File Offset: 0x00000561
		private void ON_TEXT_CHANGED(UnityEngine.Object obj)
		{
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002363 File Offset: 0x00000563
		private void LateUpdate()
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002365 File Offset: 0x00000565
		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002367 File Offset: 0x00000567
		public void OnPointerExit(PointerEventData eventData)
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002369 File Offset: 0x00000569
		public void OnPointerClick(PointerEventData eventData)
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000236B File Offset: 0x0000056B
		public void OnPointerUp(PointerEventData eventData)
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000236D File Offset: 0x0000056D
		private void RestoreCachedVertexAttributes(int index)
		{
		}

		// Token: 0x040000E9 RID: 233
		public RectTransform TextPopup_Prefab_01;

		// Token: 0x040000EA RID: 234
		private RectTransform m_TextPopup_RectTransform;

		// Token: 0x040000EB RID: 235
		private TextMeshProUGUI m_TextPopup_TMPComponent;

		// Token: 0x040000EC RID: 236
		private const string k_LinkText = "You have selected link <#ffff00>";

		// Token: 0x040000ED RID: 237
		private const string k_WordText = "Word Index: <#ffff00>";

		// Token: 0x040000EE RID: 238
		private TextMeshProUGUI m_TextMeshPro;

		// Token: 0x040000EF RID: 239
		private Canvas m_Canvas;

		// Token: 0x040000F0 RID: 240
		private Camera m_Camera;

		// Token: 0x040000F1 RID: 241
		private bool isHoveringObject;

		// Token: 0x040000F2 RID: 242
		private int m_selectedWord;

		// Token: 0x040000F3 RID: 243
		private int m_selectedLink;

		// Token: 0x040000F4 RID: 244
		private int m_lastIndex;

		// Token: 0x040000F5 RID: 245
		private Matrix4x4 m_matrix;

		// Token: 0x040000F6 RID: 246
		private TMP_MeshInfo[] m_cachedMeshInfoVertexData;
	}
}
