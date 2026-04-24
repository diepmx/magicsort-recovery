using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Touch
{
	// Token: 0x02000166 RID: 358
	public class UIRaycaster : IDisposable
	{
		// Token: 0x0600087B RID: 2171 RVA: 0x00003ED1 File Offset: 0x000020D1
		private void UpdateSortedElements(UITouchableElement obj)
		{
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00003ED3 File Offset: 0x000020D3
		public void LimitRaycastElement(Type type)
		{
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00003ED5 File Offset: 0x000020D5
		public void RemoveLimits()
		{
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00003ED7 File Offset: 0x000020D7
		private void AddUITouchableElement(UITouchableElement uiTouchableElement)
		{
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00003ED9 File Offset: 0x000020D9
		private void RemoveUITouchableElement(UITouchableElement uiTouchableElement)
		{
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00003EDB File Offset: 0x000020DB
		public bool TryGetRaycastResult(List<UITouchableElement> touchedElements, Ray ray)
		{
			return false;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00003EDE File Offset: 0x000020DE
		public void Dispose()
		{
		}

		// Token: 0x04000481 RID: 1153
		private List<UITouchableElement> _uiTouchableElements;

		// Token: 0x04000482 RID: 1154
		private List<Type> _castOnlyTheseElements;
	}
}
