using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class GeneralSpawner : MonoBehaviour
{
    public static GeneralSpawner Instance;

    [SerializeField]
    GameObject[]
        spawnObjects,
        spawnAreas;

    public GameObject
        spawnHost,
        spawnPlayers;


    void Awake()
    {
        if (CompareTag("Untagged")) tag = "MinigameBehaviour";
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        tag = "MinigameBehaviour";
        //Debug.Log(spawnHost, spawnHost);
        //Debug.Log(spawnPlayers, spawnPlayers);
    }



    Vector3 SelectRandomMeshVertex(GameObject obj)
    {
        //Mesh mesh = obj.GetComponent<MeshFilter>().mesh;
        //Debug.Log(mesh.vertices[Random.Range(0, mesh.vertexCount)]);
        //Debug.Log(obj.transform.TransformPoint(mesh.vertices[Random.Range(0, mesh.vertexCount)]));

        //if (mesh != null)
        if (obj.TryGetComponent<MeshFilter>(out MeshFilter meshfilter))
        {
            Mesh mesh = meshfilter.mesh;
            //Debug.Log(obj.transform.TransformPoint(mesh.vertices[Random.Range(0, mesh.vertexCount)]));
            return obj.transform.TransformPoint(mesh.vertices[Random.Range(0, mesh.vertexCount)]);
        }
        else
        {
            //Debug.Log(obj.transform.position);
            return obj.transform.position;
        }
    }

    public GameObject SpawnObject(int indexObject, int indexArea, Vector3 position, Transform parent, bool spawnEachObject, bool spawnOnEachArea, bool spawnRandomObject, bool spawnOnRandomArea, bool justPlaceInstance)
    {
        if (
            indexObject >= spawnObjects.Length |
            indexObject < 0 |
            indexArea >= spawnAreas.Length |
            indexArea < 0
            )
            throw new IndexOutOfRangeException("La position demandée doit être valide pour les objects et les areas");
        if (spawnObjects[indexObject] == null | spawnAreas[indexArea] == null) throw new NullReferenceException();

        int
            finalPosObj = indexObject,
            finalPosArea = indexArea;
        GameObject instance = null;

        if (justPlaceInstance)
        {
            instance = Instantiate(spawnObjects[finalPosObj], position, Quaternion.identity, parent);
        }
        else if (spawnEachObject && spawnOnEachArea)
        {
            if (spawnObjects.Length != spawnAreas.Length) throw new Exception("spawnObjects et spawnAreas ne sont pas de même taille.");
            for (int i = 0; i < spawnObjects.Length; i++)
            {
                finalPosObj = (spawnRandomObject) ? Random.Range(0, spawnObjects.Length) : i;
                finalPosArea = (spawnOnRandomArea) ? Random.Range(0, spawnAreas.Length) : i;
                instance = Instantiate(spawnObjects[finalPosObj], SelectRandomMeshVertex(spawnAreas[finalPosArea]), Quaternion.identity, parent);
            }
        }
        else if (spawnEachObject)
        {
            for (int i = 0; i < spawnObjects.Length; i++)
            {
                finalPosObj = (spawnRandomObject) ? Random.Range(0, spawnObjects.Length) : i;
                instance = Instantiate(spawnObjects[finalPosObj], SelectRandomMeshVertex(spawnAreas[finalPosArea]), Quaternion.identity, parent);
            }
        }
        else if (spawnOnEachArea)
        {
            for (int i = 0; i < spawnObjects.Length; i++)
            {
                finalPosArea = (spawnOnRandomArea) ? Random.Range(0, spawnAreas.Length) : i;
                instance = Instantiate(spawnObjects[finalPosObj], SelectRandomMeshVertex(spawnAreas[finalPosArea]), Quaternion.identity, parent);
            }
        }
        else
        {
            finalPosObj = (spawnRandomObject) ? Random.Range(0, spawnObjects.Length) : indexObject;
            finalPosArea = (spawnOnRandomArea) ? Random.Range(0, spawnAreas.Length) : indexArea;
            instance = Instantiate(spawnObjects[finalPosObj], SelectRandomMeshVertex(spawnAreas[finalPosArea]), Quaternion.identity, parent);
        }

        return instance;
    }
    public GameObject SpawnObject(int index) => SpawnObject(index, index, new Vector3(), null, false, false, false, false, false);
    public GameObject SpawnObject(Vector3 position) => SpawnObject(0, 0, position, null, false, false, false, false, true);
    public GameObject SpawnObject(int index, Vector3 position) => SpawnObject(index, index, position, null, false, false, false, false, true);
    public GameObject SpawnObject(int index, Transform parent) => SpawnObject(index, index, new Vector3(), parent, false, false, false, false, false);
    public GameObject SpawnObject(Vector3 position, Transform parent) => SpawnObject(0, 0, position, parent, false, false, false, false, true);
    public GameObject SpawnObject(int index, bool spawnEachObject, bool spawnOnEachArea, bool spawnRandomObject, bool spawnOnRandomArea) =>
        SpawnObject(index, index, new Vector3(), null, spawnEachObject, spawnOnEachArea, spawnRandomObject, spawnOnRandomArea, false);
    public GameObject SpawnObject(int index, Transform parent, bool spawnEachObject, bool spawnOnEachArea, bool spawnRandomObject, bool spawnOnRandomArea) =>
        SpawnObject(index, index, new Vector3(), parent, spawnEachObject, spawnOnEachArea, spawnRandomObject, spawnOnRandomArea, false);
    public GameObject SpawnObject(int indexObject, int indexArea) => SpawnObject(indexObject, indexArea, new Vector3(), null, false, false, false, false, false);
    public GameObject SpawnObject(int indexObject, int indexArea, Transform parent) => SpawnObject(indexObject, indexArea, new Vector3(), parent, false, false, false, false, false);
    public GameObject SpawnObject(int indexObject, int indexArea, bool spawnEachObject, bool spawnOnEachArea, bool spawnRandomObject, bool spawnOnRandomArea) =>
        SpawnObject(indexObject, indexArea, new Vector3(), null, spawnEachObject, spawnOnEachArea, spawnRandomObject, spawnOnRandomArea, false);
    public GameObject SpawnObject(int indexObject, int indexArea, Transform parent, bool spawnEachObject, bool spawnOnEachArea, bool spawnRandomObject, bool spawnOnRandomArea) =>
        SpawnObject(indexObject, indexArea, new Vector3(), parent, spawnEachObject, spawnOnEachArea, spawnRandomObject, spawnOnRandomArea, false);


    public void PlaceObject(GameObject gameObject, int indexArea, Vector3 position)
    {
        //Debug.Log(position);
        if (indexArea == -1)
        {
            gameObject.transform.position = position;
        }
        else
        {
            gameObject.transform.position = SelectRandomMeshVertex(spawnAreas[indexArea]);
        }
    }
    public void PlaceObject(GameObject gameObject, int indexArea, bool isRandom = false)
    {
        PlaceObject(gameObject, (isRandom) ? Random.Range(0, spawnAreas.Length) : indexArea, new Vector3());
    }
    public void PlaceObject(GameObject[] gameObjects, int indexArea)
    {
        for (int i = 0; i < gameObjects.Length; i++)
        {
            PlaceObject(gameObjects[i], indexArea, new Vector3());
        }
    }
    public void PlaceObject(GameObject gameObject, int[] indexAreas)
    {
        for (int i = 0; i < indexAreas.Length; i++)
        {
            PlaceObject(gameObject, indexAreas[i], new Vector3());
        }
    }
    public void PlaceObject(GameObject gameObject, Vector3 position) => PlaceObject(gameObject, -1, position);
    public void PlaceObject(GameObject[] gameObjects, Vector3 position)
    {
        for (int i = 0; i < gameObjects.Length; i++)
        {
            PlaceObject(gameObjects[i], -1, position);
        }
    }
    public void PlaceObject(GameObject gameObject, Vector3[] positions)
    {
        for (int i = 0; i < positions.Length; i++)
        {
            PlaceObject(gameObject, -1, positions[i]);
        }
    }
    public void PlaceObject(GameObject gameObject, GameObject spawnObject) => PlaceObject(gameObject, -1, SelectRandomMeshVertex(spawnObject));
}
