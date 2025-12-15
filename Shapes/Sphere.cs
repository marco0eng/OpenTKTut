using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Drawing;
using System.Drawing.Imaging;

namespace OpenTKTut.Shapes
{
    class Sphere : OGLShape
    {
        public Sphere(Vector3 center, double radius, bool AutoRotate,bool orbiting ,bool moon ,float rotatingSpeed, float RotatingRadius , float orbitingSpeed, float moonorbit , float moonSpeed, int textype)
        {
            _Center = center;
            Radius = radius;
            MeshPolygons = MeshElement.Sphere(Radius); 
            EnableAutoRotate = AutoRotate;
            Orbiting = orbiting;
            Moon = moon;
            RotatingSpeed = rotatingSpeed;
            Rotatingradius = RotatingRadius;
            OrbitingSpeed = orbitingSpeed;
            MoonOrbit = moonorbit;
            MoonSpeed = moonSpeed;
            Textype = textype;      //ID of every object in world
        }

        
        public double Radius { get; set; }
        public int Textype;

        protected override void ShapeDrawing()
        {
            
            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Fill);

            //Use the 2D texture identified by Textype for any subsequent drawing operations (like drawing the mesh)
            GL.BindTexture(TextureTarget.Texture2D, Textype);


            GL.Begin(PrimitiveType.Quads);
            //This sets the color to white for the shape until putting texture on object
            GL.Color3(new float[] { 1.0f, 1.0f, 1.0f });
            //Loops over all the polygons in the mesh (MeshPolygons)
            for (int i=0;i< MeshPolygons.Length;i++)
            {
                //Loops over each of the 4 vertices for the current polygon
                for (int j = 0; j < 4; j++)
                {
                    //Specifies the normal vector for the current vertex, which is used for lighting calculations
                    //GL.Normal3(MeshPolygons[i].Vertices[j]);
                    //Specifies the texture coordinate for the current vertex to map the texture correctly onto the polygon
                    GL.TexCoord2(MeshPolygons[i].Texcoord[j]);
                    //Specifies the position of the vertex in 3D space, which determines the shape's geometry
                    GL.Vertex3(MeshPolygons[i].Vertices[j]);
                }
               
            }
            GL.End();
            
            
        }

        
    }
}
