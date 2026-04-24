using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SimpleFileBrowser
{
	public class FileBrowser : MonoBehaviour, IListViewAdapter
	{
		public enum Permission
		{
			Denied = 0,
			Granted = 1,
			ShouldAsk = 2
		}

		public enum PickMode
		{
			Files = 0,
			Folders = 1,
			FilesAndFolders = 2
		}

		[Serializable]
		private struct FiletypeIcon
		{
			public string extension;

			public Sprite icon;
		}

		[Serializable]
		private struct QuickLink
		{
			public Environment.SpecialFolder target;

			public string name;

			public Sprite icon;
		}

		public class Filter
		{
			public readonly string name;

			public readonly string[] extensions;

			public readonly HashSet<string> extensionsSet;

			public readonly string defaultExtension;

			public readonly bool allExtensionsHaveSingleSuffix;

			internal Filter(string name)
			{
			}

			public Filter(string name, string extension)
			{
			}

			public Filter(string name, params string[] extensions)
			{
			}

			public bool MatchesExtension(string extension, bool extensionMayHaveMultipleSuffixes)
			{
				return false;
			}

			public override string ToString()
			{
				return null;
			}
		}

		public delegate void OnSuccess(string[] paths);

		public delegate void OnCancel();

		public delegate bool FileSystemEntryFilter(FileSystemEntry entry);

		public delegate void AndroidSAFDirectoryPickCallback(string rawUri, string name);

		[CompilerGenerated]
		private sealed class _003CCreateNewFolderCoroutine_003Ed__246 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public FileBrowser _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CCreateNewFolderCoroutine_003Ed__246(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CWaitForLoadDialog_003Ed__271 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PickMode pickMode;

			public bool allowMultiSelection;

			public string initialPath;

			public string initialFilename;

			public string title;

			public string loadButtonText;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CWaitForLoadDialog_003Ed__271(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CWaitForSaveDialog_003Ed__270 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PickMode pickMode;

			public bool allowMultiSelection;

			public string initialPath;

			public string initialFilename;

			public string title;

			public string saveButtonText;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CWaitForSaveDialog_003Ed__270(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const int FILENAME_INPUT_FIELD_MAX_FILE_COUNT = 7;

		private const string SAF_PICK_FOLDER_QUICK_LINK_PATH = "SAF_PICK_FOLDER";

		[SerializeField]
		private UISkin m_skin;

		private int m_skinVersion;

		private int m_skinPrevFontSize;

		private Sprite m_skinPrevDriveIcon;

		private Sprite m_skinPrevFolderIcon;

		private static bool m_askPermissions;

		private static bool m_singleClickMode;

		private static FileSystemEntryFilter m_displayedEntriesFilter;

		private static bool m_showFileOverwriteDialog;

		private static bool m_checkWriteAccessToDestinationDirectory;

		private static float m_drivesRefreshInterval;

		private static bool m_displayHiddenFilesToggle;

		private static string m_allFilesFilterText;

		private static string m_foldersFilterText;

		private static string m_pickFolderQuickLinkText;

		private static FileBrowser m_instance;

		[SerializeField]
		[Header("Settings")]
		internal int minWidth;

		[SerializeField]
		internal int minHeight;

		[SerializeField]
		private float narrowScreenWidth;

		[SerializeField]
		private float quickLinksMaxWidthPercentage;

		[SerializeField]
		private bool sortFilesByName;

		[SerializeField]
		[FormerlySerializedAs("excludeExtensions")]
		private string[] excludedExtensions;

		[SerializeField]
		private QuickLink[] quickLinks;

		private static bool quickLinksInitialized;

		private readonly HashSet<string> excludedExtensionsSet;

		[SerializeField]
		private bool generateQuickLinksForDrives;

		[SerializeField]
		private bool contextMenuShowDeleteButton;

		[SerializeField]
		private bool contextMenuShowRenameButton;

		[SerializeField]
		private bool showResizeCursor;

		[SerializeField]
		[Header("Internal References")]
		private FileBrowserMovement window;

		private RectTransform windowTR;

		private VerticalLayoutGroup windowLayoutGroup;

		[SerializeField]
		private LayoutElement[] windowResponsiveRows;

		[SerializeField]
		private RectTransform topViewNarrowScreen;

		[SerializeField]
		private Image middleView;

		[SerializeField]
		private RectTransform middleViewQuickLinks;

		private Vector2 middleViewQuickLinksOriginalSize;

		[SerializeField]
		private RectTransform middleViewFiles;

		[SerializeField]
		private Image middleViewSeparator;

		[SerializeField]
		private FileBrowserItem itemPrefab;

		private readonly List<FileBrowserItem> allItems;

		[SerializeField]
		private FileBrowserQuickLink quickLinkPrefab;

		private readonly List<FileBrowserQuickLink> allQuickLinks;

		[SerializeField]
		private Text titleText;

		[SerializeField]
		private Image titleBackground;

		[SerializeField]
		private Button backButton;

		[SerializeField]
		private Button forwardButton;

		[SerializeField]
		private Button upButton;

		[SerializeField]
		private Button moreOptionsButton;

		[SerializeField]
		private InputField pathInputField;

		[SerializeField]
		private RectTransform pathInputFieldSlotTop;

		[SerializeField]
		private RectTransform pathInputFieldSlotBottom;

		[SerializeField]
		private InputField searchInputField;

		[SerializeField]
		private RectTransform quickLinksContainer;

		[SerializeField]
		private ScrollRect quickLinksScrollRect;

		[SerializeField]
		private RectTransform filesContainer;

		[SerializeField]
		private ScrollRect filesScrollRect;

		[SerializeField]
		private RecycledListView listView;

		[SerializeField]
		private InputField filenameInputField;

		[SerializeField]
		private Text filenameInputFieldOverlayText;

		[SerializeField]
		private Image filenameImage;

		[SerializeField]
		private Dropdown filtersDropdown;

		private RectTransform filtersDropdownContainer;

		private Text filterItemTemplate;

		[SerializeField]
		private Toggle showHiddenFilesToggle;

		[SerializeField]
		private Button submitButton;

		[SerializeField]
		private Text submitButtonText;

		[SerializeField]
		private Button cancelButton;

		[SerializeField]
		private Button[] allButtons;

		[SerializeField]
		private RectTransform moreOptionsContextMenuPosition;

		[SerializeField]
		private FileBrowserRenamedItem renameItem;

		[SerializeField]
		private FileBrowserContextMenu contextMenu;

		[SerializeField]
		private FileBrowserFileOperationConfirmationPanel fileOperationConfirmationPanel;

		[SerializeField]
		private FileBrowserAccessRestrictedPanel accessRestrictedPanel;

		[SerializeField]
		private FileBrowserCursorHandler resizeCursorHandler;

		internal RectTransform rectTransform;

		private Canvas canvas;

		private FileAttributes ignoredFileAttributes;

		private FileSystemEntry[] allFileEntries;

		private readonly List<FileSystemEntry> validFileEntries;

		private readonly List<int> selectedFileEntries;

		private readonly List<string> pendingFileEntrySelection;

		private readonly List<string> submittedFileEntryPaths;

		private readonly List<string> submittedFolderPaths;

		private readonly List<FileSystemEntry> submittedFileEntriesToOverwrite;

		private int multiSelectionPivotFileEntry;

		private StringBuilder multiSelectionFilenameBuilder;

		private readonly List<Filter> filters;

		private Filter allFilesFilter;

		private readonly List<string> filterLabels;

		private bool showAllFilesFilter;

		private bool allFiltersHaveSingleSuffix;

		private bool allExcludedExtensionsHaveSingleSuffix;

		private string defaultInitialPath;

		private int currentPathIndex;

		private readonly List<string> pathsFollowed;

		private HashSet<char> invalidFilenameChars;

		private float drivesNextRefreshTime;

		private string driveQuickLinks;

		private int numberOfDriveQuickLinks;

		private bool canvasDimensionsChanged;

		private readonly CompareInfo textComparer;

		private readonly CompareOptions textCompareOptions;

		private PointerEventData nullPointerEventData;

		private string m_currentPath;

		private string m_searchString;

		private bool m_acceptNonExistingFilename;

		private PickMode m_pickerMode;

		private bool m_allowMultiSelection;

		private bool m_multiSelectionToggleSelectionMode;

		private OnSuccess onSuccess;

		private OnCancel onCancel;

		public static bool IsOpen { get; private set; }

		public static bool Success { get; private set; }

		public static string[] Result { get; private set; }

		public static UISkin Skin
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool AskPermissions
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool SingleClickMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool ShowFileOverwriteDialog
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool CheckWriteAccessToDestinationDirectory
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static float DrivesRefreshInterval
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public static bool ShowHiddenFiles
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool DisplayHiddenFilesToggle
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static string AllFilesFilterText
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string FoldersFilterText
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string PickFolderQuickLinkText
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private static FileBrowser Instance => null;

		private bool AllExtensionsHaveSingleSuffix => false;

		private string CurrentPath
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private string SearchString
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private bool AcceptNonExistingFilename
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		internal PickMode PickerMode
		{
			get
			{
				return default(PickMode);
			}
			private set
			{
			}
		}

		internal bool AllowMultiSelection
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		internal bool MultiSelectionToggleSelectionMode
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		private string Title
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private string SubmitButtonText
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private string LastBrowsedFolder
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		OnItemClickedHandler IListViewAdapter.OnItemClicked
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		int IListViewAdapter.Count => 0;

		float IListViewAdapter.ItemHeight => 0f;

		public static event FileSystemEntryFilter DisplayedEntriesFilter
		{
			add
			{
			}
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void OnRectTransformDimensionsChange()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnApplicationFocus(bool focus)
		{
		}

		ListItem IListViewAdapter.CreateItem()
		{
			return null;
		}

		void IListViewAdapter.SetItemContent(ListItem item)
		{
		}

		private void InitializeQuickLinks()
		{
		}

		private void RefreshDriveQuickLinks()
		{
		}

		private void RefreshSkin()
		{
		}

		private void OnBackButtonClicked()
		{
		}

		private void OnForwardButtonClicked()
		{
		}

		private void OnUpButtonClicked()
		{
		}

		private void OnMoreOptionsButtonClicked()
		{
		}

		internal void OnContextMenuTriggered(Vector2 pointerPos)
		{
		}

		private void ShowContextMenuAt(Vector2 position, bool isMoreOptionsMenu)
		{
		}

		private void OnSubmitButtonClicked()
		{
		}

		private void OnCancelButtonClicked()
		{
		}

		private void OnOperationSuccessful(string[] paths)
		{
		}

		private void OnOperationCanceled(bool invokeCancelCallback)
		{
		}

		private void OnPathChanged(string newPath)
		{
		}

		private void OnSearchStringChanged(string newSearchString)
		{
		}

		private void OnFilterChanged(int value)
		{
		}

		private void OnShowHiddenFilesToggleChanged(bool value)
		{
		}

		public void OnItemSelected(FileBrowserItem item, bool isDoubleClick)
		{
		}

		public void OnItemHeld(FileBrowserItem item)
		{
		}

		private void OnSAFDirectoryPicked(string rawUri, string name)
		{
		}

		private void FetchPersistedSAFQuickLinks()
		{
		}

		private char OnValidateFilenameInput(string text, int charIndex, char addedChar)
		{
			return '\0';
		}

		private void OnFilenameInputChanged(string text)
		{
		}

		public void Show(string initialPath, string initialFilename)
		{
		}

		public void Hide()
		{
		}

		public void RefreshFiles(bool pathChanged)
		{
		}

		private bool FileSystemEntryMatchesFilters(FileSystemEntry item, bool allExtensionsHaveSingleSuffix)
		{
			return false;
		}

		public void SelectAllFiles()
		{
		}

		public void DeselectAllFiles()
		{
		}

		public void CreateNewFolder()
		{
		}

		[IteratorStateMachine(typeof(_003CCreateNewFolderCoroutine_003Ed__246))]
		private IEnumerator CreateNewFolderCoroutine()
		{
			return null;
		}

		public void RenameSelectedFile()
		{
		}

		public void DeleteSelectedFiles()
		{
		}

		private void PersistFileEntrySelection()
		{
		}

		private bool AddQuickLink(Sprite icon, string name, string path)
		{
			return false;
		}

		private void ClearQuickLinksInternal()
		{
		}

		private void EnsureScrollViewIsWithinBounds()
		{
		}

		internal void EnsureWindowIsWithinBounds()
		{
		}

		internal void OnWindowDimensionsChanged(Vector2 size)
		{
		}

		internal Sprite GetIconForFileEntry(FileSystemEntry fileInfo)
		{
			return null;
		}

		internal static string GetExtensionFromFilename(string filename, bool extractOnlyLastSuffix)
		{
			return null;
		}

		private string GetPathWithoutTrailingDirectorySeparator(string path)
		{
			return null;
		}

		private void UpdateFilenameInputFieldWithSelection()
		{
		}

		private int ExtractFilenameFromInput(string input, ref int startIndex, out int nextStartIndex)
		{
			nextStartIndex = default(int);
			return 0;
		}

		private int FilenameToFileEntryIndex(string filename)
		{
			return 0;
		}

		private bool VerifyFilename(string filename)
		{
			return false;
		}

		private void RefreshFiltersDropdownWidth()
		{
		}

		private string GetInitialPath(string initialPath)
		{
			return null;
		}

		private bool CheckDirectoryWriteAccess(string path)
		{
			return false;
		}

		private bool IsCtrlKeyHeld()
		{
			return false;
		}

		public static bool ShowSaveDialog(OnSuccess onSuccess, OnCancel onCancel, PickMode pickMode, bool allowMultiSelection = false, string initialPath = null, string initialFilename = null, string title = "Save", string saveButtonText = "Save")
		{
			return false;
		}

		public static bool ShowLoadDialog(OnSuccess onSuccess, OnCancel onCancel, PickMode pickMode, bool allowMultiSelection = false, string initialPath = null, string initialFilename = null, string title = "Load", string loadButtonText = "Select")
		{
			return false;
		}

		private static bool ShowDialogInternal(OnSuccess onSuccess, OnCancel onCancel, PickMode pickMode, bool allowMultiSelection, bool acceptNonExistingFilename, string initialPath, string initialFilename, string title, string submitButtonText)
		{
			return false;
		}

		public static void HideDialog(bool invokeCancelCallback = false)
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForSaveDialog_003Ed__270))]
		public static IEnumerator WaitForSaveDialog(PickMode pickMode, bool allowMultiSelection = false, string initialPath = null, string initialFilename = null, string title = "Save", string saveButtonText = "Save")
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWaitForLoadDialog_003Ed__271))]
		public static IEnumerator WaitForLoadDialog(PickMode pickMode, bool allowMultiSelection = false, string initialPath = null, string initialFilename = null, string title = "Load", string loadButtonText = "Select")
		{
			return null;
		}

		public static bool AddQuickLink(string name, string path, Sprite icon = null)
		{
			return false;
		}

		public static void ClearQuickLinks()
		{
		}

		public static void SetExcludedExtensions(params string[] excludedExtensions)
		{
		}

		public static void SetFilters(bool showAllFilesFilter)
		{
		}

		public static void SetFilters(bool showAllFilesFilter, IEnumerable<string> filters)
		{
		}

		public static void SetFilters(bool showAllFilesFilter, params string[] filters)
		{
		}

		public static void SetFilters(bool showAllFilesFilter, IEnumerable<Filter> filters)
		{
		}

		public static void SetFilters(bool showAllFilesFilter, params Filter[] filters)
		{
		}

		private static void SetFiltersPreProcessing(bool showAllFilesFilter)
		{
		}

		private static void SetFiltersPostProcessing()
		{
		}

		public static bool SetDefaultFilter(string defaultFilter)
		{
			return false;
		}

		public static Permission CheckPermission()
		{
			return default(Permission);
		}

		public static Permission RequestPermission()
		{
			return default(Permission);
		}
	}
}
