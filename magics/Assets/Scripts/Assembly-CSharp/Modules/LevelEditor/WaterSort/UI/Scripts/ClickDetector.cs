using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Modules.LevelEditor.WaterSort.UI.Scripts
{
	// Token: 0x0200003E RID: 62
	public class ClickDetector : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerClickHandler, IPointerUpHandler, IPointerExitHandler, IPointerEnterHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
	{
		// Token: 0x06000144 RID: 324 RVA: 0x000025F8 File Offset: 0x000007F8
		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000025FA File Offset: 0x000007FA
		public void OnDrag(PointerEventData eventData)
		{
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000025FC File Offset: 0x000007FC
		public void OnEndDrag(PointerEventData eventData)
		{
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000025FE File Offset: 0x000007FE
		public void OnPointerClick(PointerEventData eventData)
		{
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00002600 File Offset: 0x00000800
		public void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00002602 File Offset: 0x00000802
		public static void SimulateClick(GameObject button)
		{
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00002604 File Offset: 0x00000804
		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00002606 File Offset: 0x00000806
		public void OnPointerExit(PointerEventData eventData)
		{
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00002608 File Offset: 0x00000808
		public void OnPointerUp(PointerEventData eventData)
		{
		}
	}
}
