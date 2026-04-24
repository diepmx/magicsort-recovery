using System.Collections.Generic;
using UnityEngine;

public class DemoToonVFX : MonoBehaviour
{
	public struct SVA
	{
		public float S;

		public float V;

		public float A;
	}

	public Transform Holder;

	public float currDistance;

	public float xRotate;

	public float yRotate;

	public float yMinLimit;

	public float yMaxLimit;

	public float prevDistance;

	private float x;

	private float y;

	[Header("GUI")]
	private float windowDpi;

	public GameObject[] Prefabs;

	private int Prefab;

	private GameObject Instance;

	private float StartColor;

	private float HueColor;

	public Texture HueTexture;

	public float[] activationTime;

	public Animator animObject;

	private ParticleSystem[] particleSystems;

	private List<SVA> svList;

	private float H;

	public bool useAnimation;

	private void Start()
	{
	}

	private void OnGUI()
	{
	}

	private void Counter(int count)
	{
	}

	private void Activate()
	{
	}

	private void LateUpdate()
	{
	}

	private static float ClampAngle(float angle, float min, float max)
	{
		return 0f;
	}
}
