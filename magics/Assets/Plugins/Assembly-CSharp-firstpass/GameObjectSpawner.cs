using UnityEngine;

public class GameObjectSpawner : MonoBehaviour
{
	public GameObject[] particles;

	public Material[] materials;

	public Color[] cameraColors;

	public int maxButtons;

	public bool spawnOnAwake;

	public bool showInfo;

	public string removeTextFromButton;

	public string removeTextFromMaterialButton;

	public float autoChangeDelay;

	public GameObject keysImage;

	private int page;

	private int pages;

	private string currentGOInfo;

	private GameObject currentGO;

	private Color currentColor;

	private bool isPS;

	private Material material;

	private bool _active;

	private int counter;

	private int matCounter;

	private int colorCounter;

	public GUIStyle bigStyle;

	public void Start()
	{
	}

	public void Update()
	{
	}

	public void NextModel()
	{
	}

	public void OnGUI()
	{
	}

	public void Info(GameObject go, int i)
	{
	}

	public void ReplaceGO(GameObject _go)
	{
	}

	public void PlayPS(ParticleSystem _ps, int _nr)
	{
	}

	public void InfoGO(GameObject _ps, int _nr)
	{
	}

	public void Instructions()
	{
	}

	public void InfoPS(ParticleSystem _ps, int _nr)
	{
	}
}
