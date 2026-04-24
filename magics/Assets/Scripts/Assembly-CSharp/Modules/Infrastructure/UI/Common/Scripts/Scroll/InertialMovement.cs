using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x02000174 RID: 372
	[Serializable]
	public class InertialMovement
	{
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x0000400C File Offset: 0x0000220C
		public float Velocity
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00004013 File Offset: 0x00002213
		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00004016 File Offset: 0x00002216
		public bool IsAboutToStop
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00004019 File Offset: 0x00002219
		public void SetLeavingSpeed(float leavingSpeed)
		{
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0000401B File Offset: 0x0000221B
		public float GetClampedSpeed(float scrollAmount)
		{
			return 0f;
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00004022 File Offset: 0x00002222
		public void SlowDown()
		{
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00004024 File Offset: 0x00002224
		public void RubberBack(int scrollDirection, float distanceFromLimit)
		{
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00004026 File Offset: 0x00002226
		public void ForceStop()
		{
		}

		// Token: 0x040004BC RID: 1212
		private float _velocity;

		// Token: 0x040004BD RID: 1213
		[SerializeField]
		private bool _isActive;

		// Token: 0x040004BE RID: 1214
		[SerializeField]
		private InertialMovementConfig _inertialMovementConfig;
	}
}
