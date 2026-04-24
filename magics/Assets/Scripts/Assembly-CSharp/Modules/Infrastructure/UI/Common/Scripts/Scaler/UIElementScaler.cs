using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scaler
{
	// Token: 0x02000183 RID: 387
	public class UIElementScaler : MonoBehaviour, IScalable
	{
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x000041D7 File Offset: 0x000023D7
		public bool IsScalable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x000041DA File Offset: 0x000023DA
		private void Awake()
		{
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x000041DC File Offset: 0x000023DC
		private void Initialize()
		{
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x000041DE File Offset: 0x000023DE
		public virtual void Scale(Vector3 scaleRatio)
		{
		}

		// Token: 0x0400050A RID: 1290
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x0400050B RID: 1291
		[SerializeField]
		private bool _isScalable;

		// Token: 0x0400050C RID: 1292
		[SerializeField]
		private bool _scaleX;

		// Token: 0x0400050D RID: 1293
		[SerializeField]
		private bool _scaleY;

		// Token: 0x0400050E RID: 1294
		[SerializeField]
		private AspectRatioSettings _aspectRatioSettings;

		// Token: 0x0400050F RID: 1295
		private Vector3 _firstScale;

		// Token: 0x04000510 RID: 1296
		private bool _initialized;
	}
}
