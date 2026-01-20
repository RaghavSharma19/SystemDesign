using System;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;

//vertex -> point
// Design Mesh model class to support objects which are defined as a list of 3d vertices with integer coordinates and list of faces.
//List of vertices should not contain duplicates. -
//Each face is defined as three vertex indices.  
//Mesh must have an AddFace public method which accepts coordinates of three points. 
//Add support for two types of Mesh variants: BeamMesh, PanelMesh.
//    These classes are different by the Title variable value: “Beam” and “Panel”
//Meshes should also support serialization to json string which contains: Title, list of vertices and list of faces where faces are indexes of its vertices.
//Create a MeshCollection with a list of mesh objects and two methods: Create and Export.
//Create will add 10,000 random Mesh objects, which contain 1000 random faces with random vertices (with coordinates 0<=coord<=100). 
//Export will write mesh json string in /export subfolder all mesh objects in json files named Mesh[Title][Index].json

//Measure time required to export all files.

namespace DoxelInterview
{   

     public enum Title
    {
            BeamMesh,
            PanelMesh
    }
    public class Mesh
    {
        protected List<Vertex> _vertices = new(); // should not contain duplicates 
        public List<int[]> _faces = new();//Each face is defined as three vertex indices. 
        public int GetOrAddVertex(Vertex vertex)
        {
            //check weather it alrready contains same vertex or not 
            foreach(var item in _vertices)
            {
                if(item.X == vertex.X && item.Y == vertex.Y && item.Z == vertex.Z)
                {
                    return _vertices.IndexOf(item);   
                }
            }
            _vertices.Add(vertex);
            return _vertices.Count - 1 ; 
        }

        public Title title {get; set ;}

        public Mesh(Title _title)
        {
            title = _title;
        }   

        public string ToJson()
        {
            var dto = new
            {
                title,
                Vericex = _vertices,
                Faces = _faces
            };
            return JsonSerializer.Serialize(dto);
        }

        public void AddFace((int x, int y, int z) a,
                    (int x, int y, int z) b,
                    (int x, int y, int z) c)
        {
            int ia = GetOrAddVertex(new Vertex(a.x, a.y, a.z));
            int ib = GetOrAddVertex(new Vertex(b.x, b.y, b.z));
            int ic = GetOrAddVertex(new Vertex(c.x, c.y, c.z));

            _faces.Add(new int[] { ia, ib, ic });
        }

    }

    public class Vertex
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        public Vertex(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    };

    public class MeshCollection
    {
        private List<Mesh> meshes = new List<Mesh>();
        private Random rnd = new Random();
        public void Create()
        {
            Random rd = new Random();
            for(int i=0; i < 10000; i++)
            {
                Mesh ms = new Mesh(i%2 == 0 ? Title.BeamMesh : Title.PanelMesh);

                for(int j=0; j < 1000; j++)
                {

                    var a = (rnd.Next(100 + 1), rnd.Next(100 + 1), rnd.Next(100 + 1));
                    var b = (rnd.Next(100 + 1), rnd.Next(100 + 1), rnd.Next(100 + 1));
                    var c = (rnd.Next(100 + 1), rnd.Next(100 + 1), rnd.Next(100 + 1));
                    ms.AddFace(a, b, c);
                }
                meshes.Add(ms);
            }

            Console.WriteLine("complteted create");
        }
        public TimeSpan Export(string folder = "export")
        {
            Directory.CreateDirectory(folder);
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < meshes.Count; i++)
            {
                var mesh = meshes[i];
                string filePath = Path.Combine(folder, $"Mesh{mesh.title}{i}.json");
                File.WriteAllText(filePath, mesh.ToJson());
            }
            Console.WriteLine("complteted export");
            sw.Stop();
            return sw.Elapsed;
        }
    }

    public class Program 
    {
        public static void Main787877(string[] args)
        {
            MeshCollection ms = new();

            ms.Create();
            TimeSpan gg = ms.Export();
            Console.WriteLine(gg.ToString());
        }
    }





}

