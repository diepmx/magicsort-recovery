using UnityEngine;

namespace Shapes
{
	[ExecuteAlways]
	public class ImmediateModePanel : MonoBehaviour
	{
		public bool drawRelativeToPanel;

		public bool useDrawingScope;

		private ImmediateModeCanvas imCanvas;

		private ImmediateModeCanvas ImCanvas => null;

		public bool Valid => false;

		public virtual void OnEnable()
		{
		}

		public virtual void OnDisable()
		{
		}

		internal void DrawPanel()
		{
		}

		public virtual void DrawPanelShapes(Rect rect)
		{
		}
	}
}
