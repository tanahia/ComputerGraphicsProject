
using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class GraphicsPipeline : MonoBehaviour
{
    public Texture2D texture;
    public float angle;
    public Outcode outcode;
    Texture2D screen;
    public GameObject screenGO;
    void Start()
    {
        Model myModel = new Model();
       // myModel.CreateUnityGameObject(texture);

        List<Vector3> verts3 = myModel.vertices;
        List<Vector4> verts = Homog(verts3);
       // Display(verts);
        //First Transformation
        //Rotation by 3 degrees about (21, 2, 2).normalized
        Vector3 axis = (new Vector3(21, 2, 2).normalized);
        Matrix4x4 rotationMatrix = Matrix4x4.TRS(
            Vector3.zero,
            Quaternion.AngleAxis(3, axis),
            Vector3.one);
        //Display(rotationMatrix);

        List<Vector4> imageAfterRotation = MatrixTransform(rotationMatrix, verts);
        //Display(imageAfterRotation);

        //2nd Transformation Scale by (3,5,2)
        Matrix4x4 scaleMatrix = Matrix4x4.TRS(
            Vector3.zero,
            Quaternion.identity,
            new Vector3(3, 5, 2)
            );
        //Display(scaleMatrix);

        List<Vector4> imageAfterScale = MatrixTransform(scaleMatrix, imageAfterRotation);
       // Display(imageAfterScale);
        Matrix4x4 translationMatrix = Matrix4x4.TRS(
             new Vector3(-2, 0, 3),
             Quaternion.identity,
             Vector3.one
             );
        //Display(translationMatrix);
        List<Vector4> imageAfterTranslation = MatrixTransform(translationMatrix, imageAfterScale);
        //Display(imageAfterTranslation);
        Matrix4x4 singleMatrixOfTransformation = translationMatrix * scaleMatrix * rotationMatrix;

       //Display(singleMatrixOfTransformation);

        List<Vector4> imageAfterTransformation = MatrixTransform(singleMatrixOfTransformation, verts);
      //Display(imageAfterTransformation);

        Vector3 camPosition = new Vector3(23, 5, 52);
        Vector3 camLookAt = new Vector3(2, 3, 2);
        Vector3 camUp = new Vector3(3, 2, 21).normalized;

        Matrix4x4 viewingMatrix = Matrix4x4.LookAt(camPosition, camLookAt, camUp);

         //Display(viewingMatrix);

        List<Vector4> imageAfterViewingMatrix = MatrixTransform(viewingMatrix, imageAfterTranslation);

        // Display(imageAfterViewingMatrix);

        List<Vector4> imageAfterSingleMatrix = MatrixTransform(singleMatrixOfTransformation, verts);

        //Display(imageAfterSingleMatrix);

        Matrix4x4 projectionMatrix = Matrix4x4.Perspective(90, 1, 0.1f, 100);
        //Display(projectionMatrix);

        List<Vector4> imageAfterProjection = MatrixTransform(projectionMatrix, imageAfterViewingMatrix);
        //Display(imageAfterProjection);

        Matrix4x4 singleEverythingMatrix = projectionMatrix * viewingMatrix * singleMatrixOfTransformation;
        //Display(singleEverythingMatrix);

        List<Vector4> imageAfterEverythingMatrix = MatrixTransform(singleEverythingMatrix, verts);
        Display(imageAfterEverythingMatrix);

        //Test Outcodes
        Outcode oc1 = new Outcode(new Vector2(-1, 1.5f));
        Outcode oc2 = new Outcode(new Vector2(1.8f, 1.2f));
       // oc1.display();
        //oc2.display();
       // (oc1 + oc2).display();
        //(oc1 * oc2).display();

        //Not in Viewport
        Vector2 lineStart1 = new Vector2( 0.5f, -2);
        Vector2 lineEnd1 = new Vector2(1, -2);

        Vector2 lineStart2 = new Vector2(0.5f, 2);
        Vector2 lineEnd2 = new Vector2(1, 2);

        Vector2 lineStart3 = new Vector2( -2, 0.5f);
        Vector2 lineEnd3 = new Vector2( -2, 1);

        Vector2 lineStart4 = new Vector2(2, 0.5f);
        Vector2 lineEnd4 = new Vector2(2, 1);

        // In Viewport
        Vector2 lineStart5 = new Vector2(0, 0);
        Vector2 lineEnd5 = new Vector2(1, 1);

        //Part of line in Viewport
        //Clipped at top edge
        Vector2 lineStart6 = new Vector2(0.1f, 2);
        Vector2 lineEnd6 = new Vector2(0f, 0.5f);

        //clipped at bottom edge
        Vector2 lineStart7 = new Vector2(0.5f, 0.2f);
        Vector2 lineEnd7 = new Vector2(0.7f, -2);

        //clipped at right edge
        Vector2 lineStart8 = new Vector2(2, 0.7f);
        Vector2 lineEnd8 = new Vector2(0.5f, 0.4f);

        //clipped at left edge
        Vector2 lineStart9 = new Vector2(0.5f, 0.3f);
        Vector2 lineEnd9 = new Vector2(0.7f, 2);

        //Start and enpoint outside viewport but part of line inside viewport
        Vector2 lineStart10 = new Vector2(0.7f, 2);
        Vector2 lineEnd10 = new Vector2(0.5f, -2);

        //Start and enpoint outside viewport but all line is outside viewport
        Vector2 lineStart11 = new Vector2(-1, 2);
        Vector2 lineEnd11 = new Vector2(1, 3);

        //print("Line: ("+lineStart1+", "+lineEnd1+") - "+LineClip(ref lineStart1, ref lineEnd1));
       // print("Line: ("+lineStart2+", "+lineEnd2+") - "+LineClip(ref lineStart2, ref lineEnd2));
       // print("Line: ("+lineStart3+", "+lineEnd3+") - "+LineClip(ref lineStart3, ref lineEnd3));
       // print("Line: ("+lineStart4+", "+lineEnd4+") - "+LineClip(ref lineStart4, ref lineEnd4));
       // print("Line: ("+lineStart5+", "+lineEnd5+") - "+LineClip(ref lineStart5, ref lineEnd5));
       // print("Line: ("+lineStart6+", "+lineEnd6+") - "+LineClip(ref lineStart6, ref lineEnd6));
       // print("Line: ("+lineStart7+", "+lineEnd7+") - "+LineClip(ref lineStart7, ref lineEnd7));
       // print("Line: ("+lineStart8+", "+lineEnd8+") - "+LineClip(ref lineStart8, ref lineEnd8));
       // print("Line: ("+lineStart9+", "+lineEnd9+") - "+LineClip(ref lineStart9, ref lineEnd9));
       // print("Line: (" + lineStart10 + ", " + lineEnd10 + ") - " + LineClip(ref lineStart10, ref lineEnd10));
       // print("Line: (" + lineStart11 + ", " + lineEnd11 + ") - " + LineClip(ref lineStart11, ref lineEnd11));

        Texture2D screen = new Texture2D(1024, 1024);

       /* List<Vector2Int> testRast = bresh(new Vector2Int(1023, 1023), new Vector2Int(0,0));
        foreach(Vector2Int p in testRast)
        {
            //print(p);
            screen.SetPixel(p.x, p.y, Color.red);

        }

        screenGO.GetComponent<Renderer>().material.mainTexture = screen;
        screen.Apply();*/
    }
    public Vector4 Proj(Vector4 v)
    {
        return new Vector4(v.x / v.w, v.y / v.w, v.z, v.w);
    }
    public Vector2Int Pixelaze(Vector4 v)
    {
        return new Vector2Int(Mathf.RoundToInt((v.x+1)/2 * 1023), Mathf.RoundToInt((v.y+1)/2 * 1023));
    }
    public List< Vector2Int> bresh(Vector2Int s,Vector2Int e)
    {
        //print(s);
        //print(e);
        int dx = e.x - s.x;
        if(dx<0) return bresh(e, s);
        int dy = e.y - s.y;
        if(dy < 0) return NegY(bresh(NegY(s), NegY(e)));
        if(dy>dx) return SwapXY(bresh(SwapXY(s), SwapXY(e)));

        int negative = 2 * (dy - dx);
        int positive = 2 * dy;
        int p= 2 * dy - dx;
        int y = s.y;
        List<Vector2Int> points = new List<Vector2Int>();
        for (int x = s.x; x <= e.x; x++)
        {
           points.Add(new Vector2Int(x, y));
            if(p < 0)
            {
                p += positive;
            }
            else
            {
                y++;
                p += negative;
            }
        }
        return points;
    }

    private List<Vector2Int> SwapXY(List<Vector2Int> vector2Ints)
    {
        List<Vector2Int> swapped = new List<Vector2Int>();
        foreach (Vector2Int p in vector2Ints)
        {
            swapped.Add(SwapXY(p));
        }
        return swapped;

    }
    private Vector2Int SwapXY(Vector2Int s)
    {
        return new Vector2Int(s.y, s.x);
    }


    private List<Vector2Int> NegY(List<Vector2Int> vector2Ints)
    {
        List<Vector2Int> result = new List<Vector2Int>();
        foreach (Vector2Int v in vector2Ints)
        {
            result.Add(NegY(v));
        }
        return result;
    }

    private Vector2Int NegY(Vector2Int s)
    {
       return new Vector2Int(s.x, -s.y);
    }

    public bool LineClip(ref Vector2 start, ref Vector2 end)
    {
        Outcode startCode = new Outcode(start);
        Outcode endCode = new Outcode(end);
        Outcode inViewport = new Outcode();

        //trivially accepted
        if((startCode + endCode) == inViewport)
        {
            return true;
        }
        //trivially rejected
        if((startCode * endCode) != inViewport)
        {
            return false;
        }

        if(startCode == inViewport)
        {
            return LineClip(ref end, ref start);
        }
       //if we are here start is not in viewport
       //if(x1=x0){top or bottom, return(x1,1 (x1, -1)}

        float m= (end.y - start.y) / (end.x - start.x);

        if (startCode.up)
        {
            // clip with top edge, y=1
            start.x = start.x + (1 - start.y) / m;
            start.y = 1;
            //print("Clipping with top edge: " + new Vector2(start.x, start.y));
            return LineClip(ref start, ref end);
        }
        if(startCode.down)
        {
            // clip with bottom edge, y=-1
            start.x = start.x + (-1 - start.y) / m;
            start.y = -1;
           // print("Clipping with bottom edge: "+new Vector2(start.x, start.y));
            return LineClip(ref start, ref end);
        }
        if (startCode.right)
        {
            // clip with right edge, x=1
            start.y = start.y + (1 - start.x) * m;
            start.x = 1;
           // print("Clipping with right edge: " + new Vector2(start.x, start.y));
            return LineClip(ref start, ref end);
        }
        if (startCode.left)
        {
            // clip with left edge, x=-1
            start.y = start.y + (-1 - start.x) * m;
            start.x = -1;
            //print("Clipping with left edge: " + new Vector2(start.x, start.y));
            return LineClip(ref start, ref end);
        }
        return false;
    }
    private List<Vector4> Homog(List<Vector3> vertices)
    {
        List<Vector4> result = new List<Vector4>();
        foreach (Vector3 v in vertices)
        {
            result.Add(new Vector4(v.x, v.y, v.z, 1f));
        }
        return result;
    }
    private List<Vector4> MatrixTransform(Matrix4x4 matrix, List<Vector4> verts)
    {
        List<Vector4> hold = new List<Vector4>();
        foreach (Vector4 v in verts)
        {
            hold.Add(matrix * v);

        }
        return hold;
    }
    void Display(List<Vector4> verts)
    {
        foreach (Vector4 v in verts)
        {
            print(v);
        }
    }
    void Display(Matrix4x4 matrix)
    {
        for (int i = 0; i < 4; i++)
        {
            {
                print(matrix.GetRow(i));
            }
        }
    }
    void AddLineToRanges(RangeX[] ranges, Vector2Int s, Vector2Int e)
    {
        //calcuklates pixels between starting and ending points
        List<Vector2Int> points = bresh(s, e);

        foreach (Vector2Int p in points)
        {
            //check wheteher y is within screen
            if (p.y >= 0 && p.y < 1024)
            {
                ranges[p.y].AddPoint(p.x);//adds the x coordinate to the range for that y coordinate
            }
        }
    }

    

    public void Update()
    { 
        angle += 1f;
        Matrix4x4 translate = Matrix4x4.TRS(new Vector3(0, 3, 10), Quaternion.identity, new Vector3(1, 1, 1));
        Matrix4x4 world = Matrix4x4.TRS(new Vector3(0, 0, 0), Quaternion.AngleAxis(angle, new Vector3(0, 0, 1).normalized), new Vector3(1, 1, 1))*translate;
        Matrix4x4 view = Matrix4x4.LookAt(Vector3.zero, new Vector3(0, 0, 1), Vector3.up);
        Matrix4x4 project = Matrix4x4.Perspective(90, 1, 0.1f, 100);

        Matrix4x4 super = project * view * world;
        Model myModel = new Model();

        List<Vector3> vertices = myModel.vertices;
        List<Vector4> verts = Homog(vertices);

        List<Vector4> transformed = MatrixTransform(super, verts);
        List<Vector2Int> pixels = new List<Vector2Int>();
        List<Vector2> lineClips = new List<Vector2>();
        

        foreach (Vector4 v in transformed)
        {
            Vector4 projected = Proj(v);
            // Vector2Int pixel = Pixelaze(projected);
            // pixels.Add(pixel);
            lineClips.Add(new Vector2(projected.x, projected.y));//store the projected coordinates for line clipping

        }
        //destroying texture to avoid memory leak
        if (screen != null)
        {
            Destroy(screen);
        }

        screen = new Texture2D(1024, 1024);

        //Converting the pixel coordinates to projected coordinates
        for (int j = 0; j < pixels.Count; j++)
        {
            lineClips.Add(new Vector2(pixels[j].x, pixels[j].y));
        }

        for (int i = 0; i < myModel.faces.Count; i++)
        {
            Vector3Int face = myModel.faces[i];

            //Getting the projected coordinates of the vertices of face for line clipping
            Vector2 v1 = lineClips[face.x];
            Vector2 v2 = lineClips[face.y];
            Vector2 v3 = lineClips[face.z];
            //print(transformed[face.x]);

            Vector4 t1 = transformed[face.x];
            Vector4 t2 = transformed[face.y];
            Vector4 t3 = transformed[face.z];

            //ranges for faces
            RangeX[] ranges = new RangeX[1024];

            for (int y = 0; y < ranges.Length; y++)
            {
                ranges[y] = new RangeX();
            }

            //Clipping the lines of the triangle and drawing them if they are within the viewport
            if (LineClip(ref v1, ref v2))
            {

                Vector2Int p1 = Pixelaze(new Vector4(v1.x, v1.y, 0, 1));
                Vector2Int p2 = Pixelaze(new Vector4(v2.x, v2.y, 0, 1));

                DrawLine(screen, p1, p2);
                AddLineToRanges(ranges, p1, p2);



                //Converting the clipped coordinates to pixel coordinates and drawing the line
                //DrawLine(screen, Pixelaze(new Vector4(v1.x, v1.y, 0, 1)), Pixelaze(new Vector4(v2.x, v2.y, 0, 1)));
            }
            if (LineClip(ref v2, ref v3) )
            {
                //convert to pixel coordinates and draw the line
                Vector2Int p2 = Pixelaze(new Vector4(v2.x, v2.y, 0, 1));
                Vector2Int p3 = Pixelaze(new Vector4(v3.x, v3.y, 0, 1));

                DrawLine(screen, p2, p3);
                AddLineToRanges(ranges, p2, p3);


                //Converting the clipped coordinates to pixel coordinates and drawing the line
                // DrawLine(screen, Pixelaze(new Vector4(v2.x, v2.y, 0, 1)), Pixelaze(new Vector4(v3.x, v3.y, 0, 1)));
            }
            if (LineClip(ref v3, ref v1) )
            {

                Vector2Int p3 = Pixelaze(new Vector4(v3.x, v3.y, 0, 1));
                Vector2Int p1 = Pixelaze(new Vector4(v1.x, v1.y, 0, 1));

                DrawLine(screen, p3, p1);
                AddLineToRanges(ranges, p3, p1);



                //Converting the clipped coordinates to pixel coordinates and drawing the line
                //DrawLine(screen, Pixelaze(new Vector4(v3.x, v3.y, 0, 1)), Pixelaze(new Vector4(v1.x, v1.y, 0, 1)));
            }
            //Filling the face using the ranges calculated from the lines
            for (int y = 0; y < ranges.Length; y++)
            {

                for (int x = ranges[y].start; x <= ranges[y].end; x++)
                {
                    if (ranges[y].start != -1)
                        screen.SetPixel(x, y, Color.red);
                }
            }

        }
        screen.Apply();
        screenGO.GetComponent<Renderer>().material.mainTexture = screen;
    }

    private void DrawLine(Texture2D screen, Vector2Int s, Vector2Int e)
    {
        List<Vector2Int> testRast = bresh(s, e);
        foreach (Vector2Int p in testRast)
        {
            //print(p);
            screen.SetPixel(p.x, p.y, Color.red);

        }
    }
}