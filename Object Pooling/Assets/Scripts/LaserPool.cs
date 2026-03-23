using UnityEngine;
using System.Collections.Generic;

public class LaserPool : MonoBehaviour
{
    [SerializeField] private GameObject laserPrefab; // Prefab para el láser
    [SerializeField] private List<GameObject> laserList; // Lista para almacenar los objetos de láser, es una lista para poder agregar o quitar objetos dinámicamente
    [SerializeField] private int poolSize = 3; // Tamaño del pool, es decir, cuántos objetos de láser queremos tener disponibles

    private static LaserPool _instance; // Instancia estática para implementar el patrón Singleton
    public static LaserPool Instance { get { return _instance; } } // Propiedad pública para acceder a la instancia del pool

    private void Awake()
    {
        if (Instance == null) // Si no hay una instancia existente, asignamos esta como la instancia del pool
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        AddLaserToPool(poolSize); // Llamamos al método para agregar objetos de láser al pool al inicio del juego, pasando el tamaño del pool como argumento
    }

    private void AddLaserToPool(int amount) // Método para agregar objetos de láser al pool, recibe la cantidad de objetos a agregar como argumento
    {
        for (int i = 0; i < amount; i++) // Iteramos desde 0 hasta la cantidad especificada para agregar más objetos de láser al pool
        {
            GameObject laser = Instantiate(laserPrefab); // Instanciamos un nuevo objeto de láser a partir del prefab
            laser.SetActive(false); // Desactivamos el objeto para que no sea visible ni interactúe en la escena
            laserList.Add(laser); // Agregamos el objeto de láser a la lista del pool
            laser.transform.parent = transform; // Establecemos el objeto de láser como hijo del objeto del pool para mantener la jerarquía organizada
        }
    }

    public GameObject RequestLaser()
    {
        for (int i = 0; i < laserList.Count; i++) // Iteramos a través de la lista de láseres para encontrar uno que esté inactivo
        {
            if (!laserList[i].activeSelf) // Si encontramos un láser que no está activo, lo activamos y lo devolvemos para su uso
            {
                laserList[i].SetActive(true); // Activamos el láser para que sea visible e interactúe en la escena
                return laserList[i]; // Devolvemos el láser encontrado para su uso
            }


        }
        AddLaserToPool(1); // Si no encontramos ningún láser inactivo, agregamos más láseres al pool para asegurarnos de que haya suficientes disponibles
        laserList[laserList.Count -1].SetActive(true); // Activamos el último láser agregado al pool para que sea visible e interactúe en la escena
        return laserList[laserList.Count - 1]; // Devolvemos el último láser agregado al pool para su uso

        //return null; 
    }
}
