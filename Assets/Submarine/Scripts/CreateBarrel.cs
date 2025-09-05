using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateBarrel : MonoBehaviour
{
	public GameObject barrilPrefab;

	public int numeroDeBarris = 10;

	public float limite = 400f;

	public float velocidadeMinima = 1f;
	public float velocidadeMaxima = 5f;

	void Start()
	{
		InvokeRepeating("barrel", 0f, 3f);
		//barrel();
	}

	private void barrel()
	{
		for (int i = 0; i < numeroDeBarris; i++)
		{
			float posX = Random.Range(-limite, limite);
			float posY = transform.position.y;
			float posZ = Random.Range(-limite, limite);

			float velocidade = Random.Range(velocidadeMinima, velocidadeMaxima);

			GameObject barril = Instantiate(barrilPrefab, new Vector3(posX, posY, posZ), Quaternion.identity);

			Rigidbody rb = barril.GetComponent<Rigidbody>();
			rb.velocity = new Vector2(0f, -velocidade);
		}
	}
}
/*{
	public GameObject createBarrel;
	public GameObject BarrelPrefab;
	public int NBarrel = 50;
	public float heightMax = 100f;
	public float vel = 5f;

	void Start()
	{
		Terrain createBarrel = GetComponent<Terrain>();

		float terrainX = createBarrel.transform.position.x;
		float terrainZ = createBarrel.transform.position.z;

		for (int i = 0; i < NBarrel; i++)
		{
			float posX = Random.Range(-terrainX, terrainX);
			float posZ = Random.Range(-terrainZ, terrainZ);

			float posY = createBarrel.SampleHeight(new Vector3(posX, 0, posZ));

			if (posY > heightMax)
			{
				posY = heightMax;
			}

			GameObject barrel = Instantiate(BarrelPrefab, new Vector3(posX, posY, posZ), Quaternion.identity);

			Rigidbody barrelRB = barrel.GetComponent<Rigidbody>();
			barrelRB.velocity = Vector3.down * vel;
		}
	}
}*/
/*
{
	public GameObject barrelPrefab;
	public Transform spawnPoint;
	public float spawnInterval = 2f;
	public float spawnForce = 10f;

	void Start()
	{
		InvokeRepeating("SpawnBarrel", 0f, spawnInterval);
	}

	void SpawnBarrel()
	{
		GameObject barrel = Instantiate(barrelPrefab, spawnPoint.position, Quaternion.identity);

		Rigidbody rb = barrel.GetComponent<Rigidbody>();

		rb.AddForce(Vector3.down * spawnForce, ForceMode.VelocityChange);
	}
}
 */