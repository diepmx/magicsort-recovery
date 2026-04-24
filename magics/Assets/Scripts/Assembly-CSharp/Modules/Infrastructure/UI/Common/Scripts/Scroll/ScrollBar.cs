using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x0200017A RID: 378
	public class ScrollBar : UITouchableElement, IDraggable
	{
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0000405B File Offset: 0x0000225B
		public int MinIndexVisible
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0000405E File Offset: 0x0000225E
		public int MaxIndexVisible
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00004061 File Offset: 0x00002261
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x00004069 File Offset: 0x00002269
		public Vector3 TotalDisplacement { get; private set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00027F64 File Offset: 0x00026164
		private Orientation Orientation
		{
			get
			{
				return Orientation.Horizontal;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x00004072 File Offset: 0x00002272
		public bool IsInitialized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000915 RID: 2325 RVA: 0x00004075 File Offset: 0x00002275
		// (remove) Token: 0x06000916 RID: 2326 RVA: 0x00004077 File Offset: 0x00002277
		public event Action OnDragged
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

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000917 RID: 2327 RVA: 0x00004079 File Offset: 0x00002279
		// (remove) Token: 0x06000918 RID: 2328 RVA: 0x0000407B File Offset: 0x0000227B
		public event Action OnInitialized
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

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000919 RID: 2329 RVA: 0x0000407D File Offset: 0x0000227D
		// (remove) Token: 0x0600091A RID: 2330 RVA: 0x0000407F File Offset: 0x0000227F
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

		// Token: 0x0600091B RID: 2331 RVA: 0x00027F7C File Offset: 0x0002617C
		public Vector3 GetBoundsSize()
		{
			return default(Vector3);
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00004081 File Offset: 0x00002281
		public void Initialize(IScrollAdapter scrollAdapter, int index = 0)
		{
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00004083 File Offset: 0x00002283
		private void CalculateMaxMin()
		{
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00004085 File Offset: 0x00002285
		private float GetScreenBottomWorldPosition()
		{
			return 0f;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00027F94 File Offset: 0x00026194
		private Vector2 GetViewSize()
		{
			return default(Vector2);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00027FAC File Offset: 0x000261AC
		public Vector3 GetColliderCenter()
		{
			return default(Vector3);
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0000408C File Offset: 0x0000228C
		private static float RubberDelta(float overStretching, float viewSize)
		{
			return 0f;
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00004093 File Offset: 0x00002293
		private bool IsExceedingTheUpperElement()
		{
			return false;
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00004096 File Offset: 0x00002296
		private bool IsNewUpElementBecameVisible()
		{
			return false;
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00004099 File Offset: 0x00002299
		private bool IsExceedingTheBottomElement()
		{
			return false;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0000409C File Offset: 0x0000229C
		private bool IsNewDownElementBecameVisible()
		{
			return false;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0000409F File Offset: 0x0000229F
		private void Drag(float scrollAmount)
		{
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x000040A1 File Offset: 0x000022A1
		private void ChangeContentPosition(float scrollAmount, float contentNewPosition)
		{
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x000040A3 File Offset: 0x000022A3
		private void UpdateScrollAdapterViews(int previousMinIndexVisible, int previousMaxIndexVisible, int currentMinIndexVisible, int currentMaxIndexVisible)
		{
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x000040A5 File Offset: 0x000022A5
		private void MoveContentUp()
		{
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x000040A7 File Offset: 0x000022A7
		public void MoveContentDown()
		{
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x000040A9 File Offset: 0x000022A9
		public void IncreaseMaxIndexVisible(int value)
		{
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x000040AB File Offset: 0x000022AB
		private void UpdateScrollElementsBounds()
		{
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00027FC4 File Offset: 0x000261C4
		private Vector3 GetDisplacement(float scrollAmount, float contentNewPosition)
		{
			return default(Vector3);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x000040AD File Offset: 0x000022AD
		private float GetResistedScrollAmount(float scrollAmount, float distanceFromLimit)
		{
			return 0f;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x000040B4 File Offset: 0x000022B4
		private bool IsContentExceedingUpperLimitAndScrolledUp(float scrollAmount, float contentPosition)
		{
			return false;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x000040B7 File Offset: 0x000022B7
		private bool IsContentExceedingUpper(float contentPosition)
		{
			return false;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x000040BA File Offset: 0x000022BA
		private bool IsContentExceedingLowerLimitAndScrolledDown(float scrollAmount, float contentPosition)
		{
			return false;
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x000040BD File Offset: 0x000022BD
		private bool IsContentExceedingLowerLimit(float contentPosition)
		{
			return false;
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x000040C0 File Offset: 0x000022C0
		private bool DoesContentMovingUp(float scrollAmount)
		{
			return false;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x000040C3 File Offset: 0x000022C3
		public override void OnTouchDown(Vector2 position)
		{
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x000040C5 File Offset: 0x000022C5
		public override void OnTouchCancel(Vector2 position)
		{
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x000040C7 File Offset: 0x000022C7
		public void OnDragStart(Vector2 position)
		{
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x000040C9 File Offset: 0x000022C9
		public void OnDrag(Vector2 position)
		{
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x000040CB File Offset: 0x000022CB
		public bool IsDragging()
		{
			return false;
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x000040CE File Offset: 0x000022CE
		public override void OnTouchUp(Vector2 position)
		{
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x000040D0 File Offset: 0x000022D0
		private float GetClampedScrollAmount(Vector2 displacementLastTouchAndCurrent)
		{
			return 0f;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x000040D7 File Offset: 0x000022D7
		[Button]
		public void MoveTo(int index)
		{
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x000040D9 File Offset: 0x000022D9
		public Tween MoveTo(int index, float duration)
		{
			return null;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x000040DC File Offset: 0x000022DC
		public void Update()
		{
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x000040DE File Offset: 0x000022DE
		private float GetDistanceFromUpperLimit()
		{
			return 0f;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x000040E5 File Offset: 0x000022E5
		private float GetDistanceFromLowerLimit()
		{
			return 0f;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x000040EC File Offset: 0x000022EC
		public void Dispose()
		{
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x000040EE File Offset: 0x000022EE
		public void RecalculateVisibleItems()
		{
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000040F0 File Offset: 0x000022F0
		public float GetScrollNormalizedPosition()
		{
			return 0f;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000040F7 File Offset: 0x000022F7
		private void RefreshVisibleItems()
		{
		}

		// Token: 0x040004CB RID: 1227
		[SerializeField]
		private Transform _contentTransform;

		// Token: 0x040004CC RID: 1228
		private IScrollAdapter _scrollAdapter;

		// Token: 0x040004CD RID: 1229
		private int _minIndexVisible;

		// Token: 0x040004CE RID: 1230
		private int _maxIndexVisible;

		// Token: 0x040004CF RID: 1231
		private Vector2 _lastTouchPosition;

		// Token: 0x040004D0 RID: 1232
		private Vector2 _lastTouchDownPosition;

		// Token: 0x040004D2 RID: 1234
		[SerializeField]
		private InertialMovement _inertialMovement;

		// Token: 0x040004D3 RID: 1235
		[SerializeField]
		private float _scrollResistance;

		// Token: 0x040004D4 RID: 1236
		private MaxMin _contentTransformMaxMin;

		// Token: 0x040004D5 RID: 1237
		private bool _isDragging;

		// Token: 0x040004D6 RID: 1238
		private bool _isUnderUserControl;

		// Token: 0x040004D7 RID: 1239
		private Tween _moveTween;

		// Token: 0x040004D8 RID: 1240
		private Bounds _colliderLocalBounds;

		// Token: 0x040004D9 RID: 1241
		private Queue<float> _displacementQueue;

		// Token: 0x040004DA RID: 1242
		[SerializeField]
		private Transform _upperPosition;

		// Token: 0x040004DB RID: 1243
		[SerializeField]
		private Transform _lowerPosition;

		// Token: 0x040004DC RID: 1244
		private bool _isInitialized;
	}
}
