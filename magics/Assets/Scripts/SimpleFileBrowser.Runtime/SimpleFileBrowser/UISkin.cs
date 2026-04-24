using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SimpleFileBrowser
{
	[CreateAssetMenu(fileName = "UI Skin", menuName = "yasirkula/SimpleFileBrowser/UI Skin", order = 111)]
	public class UISkin : ScriptableObject
	{
		private int m_version;

		[Header("General")]
		[SerializeField]
		private Font m_font;

		[SerializeField]
		private int m_fontSize;

		[SerializeField]
		private float m_rowHeight;

		[SerializeField]
		private float m_rowSpacing;

		[Header("File Browser Window")]
		[SerializeField]
		private Color m_windowColor;

		[SerializeField]
		private Color m_filesListColor;

		[SerializeField]
		private Color m_filesVerticalSeparatorColor;

		[SerializeField]
		private Color m_titleBackgroundColor;

		[SerializeField]
		private Color m_titleTextColor;

		[SerializeField]
		private Color m_windowResizeGizmoColor;

		[SerializeField]
		private Color m_headerButtonsColor;

		[SerializeField]
		private Sprite m_windowResizeGizmo;

		[SerializeField]
		private Sprite m_headerBackButton;

		[SerializeField]
		private Sprite m_headerForwardButton;

		[SerializeField]
		private Sprite m_headerUpButton;

		[SerializeField]
		private Sprite m_headerContextMenuButton;

		[SerializeField]
		[Header("Input Fields")]
		private Color m_inputFieldNormalBackgroundColor;

		[SerializeField]
		private Color m_inputFieldInvalidBackgroundColor;

		[SerializeField]
		private Color m_inputFieldTextColor;

		[SerializeField]
		private Color m_inputFieldPlaceholderTextColor;

		[SerializeField]
		private Color m_inputFieldSelectedTextColor;

		[SerializeField]
		private Color m_inputFieldCaretColor;

		[SerializeField]
		private Sprite m_inputFieldBackground;

		[Header("Buttons")]
		[SerializeField]
		private Color m_buttonColor;

		[SerializeField]
		private Color m_buttonTextColor;

		[SerializeField]
		private Sprite m_buttonBackground;

		[Header("Dropdowns")]
		[SerializeField]
		private Color m_dropdownColor;

		[SerializeField]
		private Color m_dropdownTextColor;

		[SerializeField]
		private Color m_dropdownArrowColor;

		[SerializeField]
		private Color m_dropdownCheckmarkColor;

		[SerializeField]
		private Sprite m_dropdownBackground;

		[SerializeField]
		private Sprite m_dropdownArrow;

		[SerializeField]
		private Sprite m_dropdownCheckmark;

		[Header("Toggles")]
		[SerializeField]
		private Color m_toggleColor;

		[SerializeField]
		private Color m_toggleTextColor;

		[SerializeField]
		private Color m_toggleCheckmarkColor;

		[SerializeField]
		private Sprite m_toggleBackground;

		[SerializeField]
		private Sprite m_toggleCheckmark;

		[SerializeField]
		[Header("Scrollbars")]
		private Color m_scrollbarBackgroundColor;

		[SerializeField]
		private Color m_scrollbarColor;

		[Header("Files")]
		[SerializeField]
		private float m_fileHeight;

		[SerializeField]
		private float m_fileIconsPadding;

		[SerializeField]
		private Color m_fileNormalBackgroundColor;

		[SerializeField]
		private Color m_fileAlternatingBackgroundColor;

		[SerializeField]
		private Color m_fileHoveredBackgroundColor;

		[SerializeField]
		private Color m_fileSelectedBackgroundColor;

		[SerializeField]
		private Color m_fileNormalTextColor;

		[SerializeField]
		private Color m_fileSelectedTextColor;

		[Header("File Icons")]
		[SerializeField]
		private Sprite m_folderIcon;

		[SerializeField]
		private Sprite m_driveIcon;

		[SerializeField]
		private Sprite m_defaultFileIcon;

		[SerializeField]
		private FiletypeIcon[] m_filetypeIcons;

		[NonSerialized]
		private bool initializedFiletypeIcons;

		private Dictionary<string, Sprite> filetypeToIcon;

		[NonSerialized]
		private bool m_allIconExtensionsHaveSingleSuffix;

		[SerializeField]
		private Sprite m_fileMultiSelectionToggleOffIcon;

		[SerializeField]
		private Sprite m_fileMultiSelectionToggleOnIcon;

		[SerializeField]
		[Header("Context Menu")]
		private Color m_contextMenuBackgroundColor;

		[SerializeField]
		private Color m_contextMenuTextColor;

		[SerializeField]
		private Color m_contextMenuSeparatorColor;

		[Header("Popup Panels")]
		[SerializeField]
		[FormerlySerializedAs("m_deletePanelBackgroundColor")]
		private Color m_popupPanelsBackgroundColor;

		[SerializeField]
		[FormerlySerializedAs("m_deletePanelTextColor")]
		private Color m_popupPanelsTextColor;

		[SerializeField]
		[FormerlySerializedAs("m_deletePanelBackground")]
		private Sprite m_popupPanelsBackground;

		public int Version => 0;

		public Font Font
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int FontSize
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float RowHeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float RowSpacing
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color WindowColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color FilesListColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color FilesVerticalSeparatorColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color TitleBackgroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color TitleTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color WindowResizeGizmoColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color HeaderButtonsColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Sprite WindowResizeGizmo
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Sprite HeaderBackButton
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Sprite HeaderForwardButton
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Sprite HeaderUpButton
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Sprite HeaderContextMenuButton
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Color InputFieldNormalBackgroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color InputFieldInvalidBackgroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color InputFieldTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color InputFieldPlaceholderTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color InputFieldSelectedTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color InputFieldCaretColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Sprite InputFieldBackground
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Color ButtonColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color ButtonTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Sprite ButtonBackground
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Color DropdownColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color DropdownTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color DropdownArrowColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color DropdownCheckmarkColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Sprite DropdownBackground
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Sprite DropdownArrow
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Sprite DropdownCheckmark
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Color ToggleColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color ToggleTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color ToggleCheckmarkColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Sprite ToggleBackground
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Sprite ToggleCheckmark
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Color ScrollbarBackgroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color ScrollbarColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public float FileHeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float FileIconsPadding
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color FileNormalBackgroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color FileAlternatingBackgroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color FileHoveredBackgroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color FileSelectedBackgroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color FileNormalTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color FileSelectedTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Sprite FolderIcon
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Sprite DriveIcon
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Sprite DefaultFileIcon
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public FiletypeIcon[] FiletypeIcons
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool AllIconExtensionsHaveSingleSuffix => false;

		public Sprite FileMultiSelectionToggleOffIcon
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Sprite FileMultiSelectionToggleOnIcon
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Color ContextMenuBackgroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color ContextMenuTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color ContextMenuSeparatorColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color PopupPanelsBackgroundColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color PopupPanelsTextColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Sprite PopupPanelsBackground
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[ContextMenu("Refresh UI")]
		private void Invalidate()
		{
		}

		public void ApplyTo(Text text, Color textColor)
		{
		}

		public void ApplyTo(InputField inputField)
		{
		}

		public void ApplyTo(Button button)
		{
		}

		public void ApplyTo(Dropdown dropdown)
		{
		}

		public void ApplyTo(Toggle toggle)
		{
		}

		public void ApplyTo(Scrollbar scrollbar)
		{
		}

		public Sprite GetIconForFileEntry(FileSystemEntry fileInfo, bool extensionMayHaveMultipleSuffixes)
		{
			return null;
		}

		private void InitializeFiletypeIcons()
		{
		}
	}
}
