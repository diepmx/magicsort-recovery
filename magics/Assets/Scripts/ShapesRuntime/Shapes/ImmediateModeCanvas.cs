using System;
using System.Collections.Generic;
using UnityEngine;

namespace Shapes
{
	[ExecuteAlways]
	[RequireComponent(typeof(Canvas))]
	public class ImmediateModeCanvas : ImmediateModeShapeDrawer
	{
		private Canvas canvas;

		private RectTransform canvasRectTf;

		private Camera camUI;

		private List<ImmediateModePanel> panels;

		private const double DEG_TO_RAD = Math.PI / 180.0;

		private Canvas Canvas => null;

		private RectTransform CanvasRectTf => null;

		private Camera CamUI => null;

		public bool IsCameraBasedUI => false;

		public void Add(ImmediateModePanel panel)
		{
		}

		public void Remove(ImmediateModePanel panel)
		{
		}

		protected void DrawPanels()
		{
		}

		public override void DrawShapes(Camera cam)
		{
		}

		private bool CanUseSimpleCameraMatrix(Camera cam)
		{
			return false;
		}

		private Matrix4x4 GetCanvasToWorldMatrix(Camera cam)
		{
			return default(Matrix4x4);
		}

		public virtual void DrawCanvasShapes(Rect rect)
		{
		}
	}
}
