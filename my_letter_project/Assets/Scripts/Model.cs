using System.Collections.Generic;
using UnityEngine;

public class Model
{
    List<Vector3Int> faces = new List<Vector3Int>();
    List<Vector3> vertices = new List<Vector3>();
    List<Vector2> texture_coordinates = new List<Vector2>();
    List<Vector3Int> texture_index_list = new List<Vector3Int>();
    List<Vector3> normals = new List<Vector3>();

    public Model()
    {
        addVertices();
        addFaces();
        addTextureCoords();
        addTextureIndex();
        addNormals();
    }

    private void addVertices() 
    {
        // Front Face Vertices
        vertices.Add(new Vector3(-2f, 4f, -1f)); // Vertex 0
        vertices.Add(new Vector3(2f, 4f, -1f)); // Vertex 1
        vertices.Add(new Vector3(-3f, 3f, -1f)); // Vertex 2
        vertices.Add(new Vector3(3f, 3f, -1f)); // Vertex 3
        vertices.Add(new Vector3(-2f, 2f, -1f)); // Vertex 4
        vertices.Add(new Vector3(-1f, 2f, -1f)); // Vertex 5
        vertices.Add(new Vector3(1f, 2f, -1f)); // Vertex 6
        vertices.Add(new Vector3(2f, 2f, -1f)); // Vertex 7
        vertices.Add(new Vector3(-1f, -3f, -1f)); // Vertex 8
        vertices.Add(new Vector3(1f, -3f, -1f)); // Vertex 9
        vertices.Add(new Vector3(0f, -4f, -1f)); // Vertex 10
        
        // Back Face Vertices
        vertices.Add(new Vector3(-2f, 4f, 1f)); // Vertex 11
        vertices.Add(new Vector3(2f, 4f, 1f)); // Vertex 12
        vertices.Add(new Vector3(-3f, 3f, 1f)); // Vertex 13
        vertices.Add(new Vector3(3f, 3f, 1f)); // Vertex 14
        vertices.Add(new Vector3(-2f, 2f, 1f)); // Vertex 15
        vertices.Add(new Vector3(-1f, 2f, 1f)); // Vertex 16
        vertices.Add(new Vector3(1f, 2f, 1f)); // Vertex 17
        vertices.Add(new Vector3(2f, 2f, 1f)); // Vertex 18
        vertices.Add(new Vector3(-1f, -3f, 1f)); // Vertex 19
        vertices.Add(new Vector3(1f, -3f, 1f)); // Vertex 20
        vertices.Add(new Vector3(0f, -4f, 1f)); // Vertex 21
    }

    private void addFaces()
    {
        // Front Faces
        faces.Add(new Vector3Int(0, 2, 4)); // Face 0
        faces.Add(new Vector3Int(0, 4, 1)); // Face 1
        faces.Add(new Vector3Int(1, 4, 7)); // Face 2
        faces.Add(new Vector3Int(1, 7, 3)); // Face 3
        faces.Add(new Vector3Int(5, 9, 6)); // Face 4
        faces.Add(new Vector3Int(5, 8, 9)); // Face 5
        faces.Add(new Vector3Int(8, 10, 9)); // Face 6
        
        // Back Faces
        faces.Add(new Vector3Int(11, 15, 13)); // Face 7
        faces.Add(new Vector3Int(12, 15, 11)); // Face 8
        faces.Add(new Vector3Int(12, 18, 15)); // Face 9
        faces.Add(new Vector3Int(12, 14, 18)); // Face 10
        faces.Add(new Vector3Int(17, 20, 16)); // Face 11
        faces.Add(new Vector3Int(16, 20, 19)); // Face 12
        faces.Add(new Vector3Int(20, 21, 19)); // Face 13
        
        // Top Faces
        faces.Add(new Vector3Int(0, 1, 11)); // Face 14
        faces.Add(new Vector3Int(11, 1, 12)); // Face 15
        
        // Left Faces
        faces.Add(new Vector3Int(2, 0, 11)); // Face 16
        faces.Add(new Vector3Int(2, 11, 13)); // Face 17
        faces.Add(new Vector3Int(4, 2, 13)); // Face 18
        faces.Add(new Vector3Int(4, 13, 15)); // Face 19
        faces.Add(new Vector3Int(5, 4, 15)); // Face 20
        faces.Add(new Vector3Int(5, 15, 16)); // Face 21
        faces.Add(new Vector3Int(8, 5, 16)); // Face 22
        faces.Add(new Vector3Int(8, 16, 19)); // Face 23
        faces.Add(new Vector3Int(10, 8, 19)); // Face 24
        faces.Add(new Vector3Int(10, 19, 21)); // Face 25
        
        // Right Faces
        faces.Add(new Vector3Int(12, 1, 3)); // Face 26
        faces.Add(new Vector3Int(12, 3, 14)); // Face 27
        faces.Add(new Vector3Int(14, 3, 7)); // Face 28
        faces.Add(new Vector3Int(14, 7, 18)); // Face 29
        faces.Add(new Vector3Int(7, 6, 18)); // Face 30
        faces.Add(new Vector3Int(6, 17, 18)); // Face 31
        faces.Add(new Vector3Int(17, 6, 9)); // Face 32
        faces.Add(new Vector3Int(17, 9, 20)); // Face 33
        faces.Add(new Vector3Int(20, 9, 10)); // Face 34
        faces.Add(new Vector3Int(20, 10, 21)); // Face 35

    }

    private void addTextureCoords()
    {
        texture_coordinates.Add(new Vector2(0.1f, 0.05f)); // 0
        texture_coordinates.Add(new Vector2(0.31f, 0.05f)); // 1
        texture_coordinates.Add(new Vector2(0.52f, 0.05f)); // 2
        texture_coordinates.Add(new Vector2(0.73f, 0.05f)); // 3
        texture_coordinates.Add(new Vector2(0.05f, 0.1f)); // 4
        texture_coordinates.Add(new Vector2(0.36f, 0.1f)); // 5
        texture_coordinates.Add(new Vector2(0.47f, 0.1f)); // 6
        texture_coordinates.Add(new Vector2(0.78f, 0.1f)); // 7
        texture_coordinates.Add(new Vector2(0.1f, 0.16f)); // 8
        texture_coordinates.Add(new Vector2(0.16f, 0.16f)); // 9
        texture_coordinates.Add(new Vector2(0.26f, 0.16f)); // 10
        texture_coordinates.Add(new Vector2(0.31f, 0.16f)); // 11
        texture_coordinates.Add(new Vector2(0.52f, 0.15f)); // 12
        texture_coordinates.Add(new Vector2(0.57f, 0.15f)); // 13
        texture_coordinates.Add(new Vector2(0.68f, 0.15f)); // 14
        texture_coordinates.Add(new Vector2(0.73f, 0.15f)); // 15
        texture_coordinates.Add(new Vector2(0.16f, 0.42f)); // 16
        texture_coordinates.Add(new Vector2(0.26f, 0.42f)); // 17
        texture_coordinates.Add(new Vector2(0.56f, 0.41f)); // 18
        texture_coordinates.Add(new Vector2(0.68f, 0.41f)); // 19
        texture_coordinates.Add(new Vector2(0.21f, 0.47f)); // 20
        texture_coordinates.Add(new Vector2(0.63f, 0.47f)); // 21
        texture_coordinates.Add(new Vector2(0.06f, 0.55f)); // 22
        texture_coordinates.Add(new Vector2(0.32f, 0.55f)); // 23
        texture_coordinates.Add(new Vector2(0.06f, 0.6f)); // 24
        texture_coordinates.Add(new Vector2(0.32f, 0.6f)); // 25
        texture_coordinates.Add(new Vector2(0.11f, 0.62f)); // 26
        texture_coordinates.Add(new Vector2(0.32f, 0.62f)); // 27
        texture_coordinates.Add(new Vector2(0.11f, 0.66f)); // 28
        texture_coordinates.Add(new Vector2(0.32f, 0.66f)); // 29
        texture_coordinates.Add(new Vector2(0.27f, 0.68f)); // 30
        texture_coordinates.Add(new Vector2(0.32f, 0.68f)); // 31
        texture_coordinates.Add(new Vector2(0.27f, 0.73f)); // 32
        texture_coordinates.Add(new Vector2(0.32f, 0.73f)); // 33
    }

    private void addTextureIndex()
    {
        // Font Faces
        texture_index_list.Add(new Vector3Int(0, 4, 8)); // 0
        texture_index_list.Add(new Vector3Int(0, 8, 1)); // 1
        texture_index_list.Add(new Vector3Int(1, 8, 11)); // 2
        texture_index_list.Add(new Vector3Int(1, 11, 5)); // 3
        texture_index_list.Add(new Vector3Int(9, 17, 10)); // 4
        texture_index_list.Add(new Vector3Int(9, 16, 17)); // 5
        texture_index_list.Add(new Vector3Int(16, 20, 17)); // 6
        
        // Back Faces
        texture_index_list.Add(new Vector3Int(3, 15, 7)); // 7
        texture_index_list.Add(new Vector3Int(2, 15, 3)); // 8
        texture_index_list.Add(new Vector3Int(2, 12, 15)); // 9
        texture_index_list.Add(new Vector3Int(2, 6, 12)); // 10
        texture_index_list.Add(new Vector3Int(13, 18, 14)); // 11
        texture_index_list.Add(new Vector3Int(14, 18, 19)); // 12
        texture_index_list.Add(new Vector3Int(18, 21, 19)); // 13
        
        // Top Faces
        texture_index_list.Add(new Vector3Int(28, 29, 26)); // 14
        texture_index_list.Add(new Vector3Int(26, 29, 27)); // 15
        
        // Left Faces
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 16
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 17
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 18
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 19
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 20
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 21
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 22
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 23
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 24
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 25
        
        // Right Faces
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 26
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 27
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 28
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 29
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 30
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 31
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 32
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 33
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 34
        texture_index_list.Add(new Vector3Int(0, 0, 0)); // 35
    }

    private void addNormals()
    {
        
    }

    public GameObject CreateUnityGameObject()
    {
        Mesh mesh = new Mesh();
        GameObject newGO = new GameObject();

        MeshFilter mesh_filter = newGO.AddComponent<MeshFilter>();
        MeshRenderer mesh_renderer = newGO.AddComponent<MeshRenderer>();

        List<Vector3> coords = new List<Vector3>();
        List<int> dummy_indices = new List<int>();
        /*List<Vector2> text_coords = new List<Vector2>();
        List<Vector3> normalz = new List<Vector3>();*/
        //fghfg
        for (int i = 0; i < faces.Count; i++)
        {
            //Vector3 normal_for_face = normals[i];

            //normal_for_face = new Vector3(normal_for_face.x, normal_for_face.y, -normal_for_face.z);

            coords.Add(vertices[faces[i].x]); dummy_indices.Add(i * 3); //text_coords.Add(texture_coordinates[texture_index_list[i].x]); normalz.Add(normal_for_face);

            coords.Add(vertices[faces[i].y]); dummy_indices.Add(i * 3 + 2); //text_coords.Add(texture_coordinates[texture_index_list[i].y]); normalz.Add(normal_for_face);

            coords.Add(vertices[faces[i].z]); dummy_indices.Add(i * 3 + 1); //text_coords.Add(texture_coordinates[texture_index_list[i].z]); normalz.Add(normal_for_face);
        }

        mesh.vertices = coords.ToArray();
        mesh.triangles = dummy_indices.ToArray();
        /*mesh.uv = text_coords.ToArray();
        mesh.normals = normalz.ToArray();*/
        mesh_filter.mesh = mesh;

        return newGO;
    }
}
