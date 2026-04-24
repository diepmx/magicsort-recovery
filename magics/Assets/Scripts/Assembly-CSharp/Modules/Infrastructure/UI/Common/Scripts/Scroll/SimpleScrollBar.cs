using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x0200017E RID: 382
	public class SimpleScrollBar : UITouchableElement, IDraggable
	{
		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000959 RID: 2393 RVA: 0x0000412C File Offset: 0x0000232C
		// (remove) Token: 0x0600095A RID: 2394 RVA: 0x0000412E File Offset: 0x0000232E
		public event Action<Direction, float> OnDragEnd
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x00004130 File Offset: 0x00002330
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x00004138 File Offset: 0x00002338
		public Vector3 TotalDisplacement { get; private set; }

		// Token: 0x0600095D RID: 2397 RVA: 0x00004141 File Offset: 0x00002341
		public void SetContentLocalLimits(MaxMin contentElementsMaxMinLocalPositions)
		{
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00004143 File Offset: 0x00002343
		private void Drag(float scrollAmount)
		{
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00004145 File Offset: 0x00002345
		private void ChangeContentPosition(float scrollAmount, float contentNewPosition)
		{
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00004147 File Offset: 0x00002347
		private void UpdateParallaxObjects(Vector3 displacement)
		{
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00004149 File Offset: 0x00002349
		public void SetParallaxYPosition(float y)
		{
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00027FF4 File Offset: 0x000261F4
		private Vector3 GetDisplacement(float scrollAmount, float contentNewPosition)
		{
			return default(Vector3);
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0000414B File Offset: 0x0000234B
		private bool IsContentExceedingUpperLimitAndScrolledUp(float scrollAmount, float contentPosition)
		{
			return false;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0000414E File Offset: 0x0000234E
		private bool IsContentExceedingUpper(float contentPosition)
		{
			return false;
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00004151 File Offset: 0x00002351
		private bool IsContentExceedingLowerLimitAndScrolledDown(float scrollAmount, float contentPosition)
		{
			return false;
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00004154 File Offset: 0x00002354
		private bool IsContentExceedingLowerLimit(float contentPosition)
		{
			return false;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00004157 File Offset: 0x00002357
		private float GetResistedScrollAmount(float scrollAmount, float distanceFromLimit)
		{
			return 0f;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0000415E File Offset: 0x0000235E
		public override void OnTouchDown(Vector2 position)
		{
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00004160 File Offset: 0x00002360
		public override void OnTouchUp(Vector2 position)
		{
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00004162 File Offset: 0x00002362
		public override void OnTouchCancel(Vector2 position)
		{
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x00004164 File Offset: 0x00002364
		public void OnDragStart(Vector2 position)
		{
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x00004166 File Offset: 0x00002366
		public void OnDrag(Vector2 position)
		{
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00004168 File Offset: 0x00002368
		private float GetClampedScrollAmount(Vector2 displacementLastTouchAndCurrent)
		{
			return 0f;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0000416F File Offset: 0x0000236F
		public void ForceStopInertialMovement()
		{
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00004171 File Offset: 0x00002371
		public void Update()
		{
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00004173 File Offset: 0x00002373
		private float GetDistanceFromUpperLimit()
		{
			return 0f;
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0000417A File Offset: 0x0000237A
		private float GetDistanceFromLowerLimit()
		{
			return 0f;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00004181 File Offset: 0x00002381
		[Button]
		public void MoveTo(float localPosition)
		{
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00004183 File Offset: 0x00002383
		[Button]
		public Tween MoveToTween(float localPosition, float duration, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00004186 File Offset: 0x00002386
		[Button]
		public Tween MoveToTween(Vector3 localPosition, float duration)
		{
			return null;
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00004189 File Offset: 0x00002389
		public bool IsDragging()
		{
			return false;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0000418C File Offset: 0x0000238C
		public void Dispose()
		{
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0000418E File Offset: 0x0000238E
		public void SetDisplacement(Vector3 cachedTotalDisplacement)
		{
		}

		// Token: 0x040004EA RID: 1258
		[SerializeField]
		private float _scrollResistance;

		// Token: 0x040004EB RID: 1259
		[SerializeField]
		private InertialMovement _inertialMovement;

		// Token: 0x040004EC RID: 1260
		[SerializeField]
		private Transform _contentTransform;

		// Token: 0x040004ED RID: 1261
		[SerializeField]
		private Direction _elementPlacementDirection;

		// Token: 0x040004EE RID: 1262
		[SerializeField]
		private Orientation _scrollOrientation;

		// Token: 0x040004F0 RID: 1264
		private Vector2 _lastTouchPosition;

		// Token: 0x040004F1 RID: 1265
		private Vector2 _lastTouchDownPosition;

		// Token: 0x040004F3 RID: 1267
		public Tween _moveTween;

		// Token: 0x040004F4 RID: 1268
		private Bounds _colliderLocalBounds;

		// Token: 0x040004F5 RID: 1269
		private Queue<float> _displacementQueue;

		// Token: 0x040004F6 RID: 1270
		private bool _isDragging;

		// Token: 0x040004F7 RID: 1271
		private bool _isUnderUserControl;

		// Token: 0x040004F8 RID: 1272
		private bool _isLocalLimitsSet;

		// Token: 0x040004F9 RID: 1273
		private MaxMin _contentTransformMaxMin;

		// Token: 0x040004FA RID: 1274
		[SerializeField]
		private List<Transform> _parallaxObjects;

		// Token: 0x040004FB RID: 1275
		[SerializeField]
		private float _parallaxFactor;
	}
}
