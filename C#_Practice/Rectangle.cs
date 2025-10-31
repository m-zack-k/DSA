using System;

class Rectangle{
    int px, py, qx, qy, xLength, yLength;

    public Rectangle((int x, int y)p, (int x, int y)q){
        px = p.x;
        py = p.y;
        qx =  q.x;
        qy = q.y;
        xLength = qx - px;
        yLength = qy - py;
    }

    public (int, int) upperLeft(){
        return (px, py);
    }
    public (int, int) lowerRight(){
        return (qx, qy);
    }

    public string str(){
        return $"({px}, {py}) - ({qx}, {qy})";
    }

    public int perimeter(){
        return 2*xLength + 2*yLength;
    }

    public int area(){
        return xLength * yLength;
    }

    public bool contains(Rectangle r){
        return r.px >= px && r.qx <= qx && r.py >= py && r.qy <= qy;
    }
    public bool overlap(Rectangle r){
        return px < r.qx && r.px < qx && r.py < qy && r.qy > py;
    }
    public Rectangle intersect(Rectangle r){
        if (!overlap(r)){
            return new Rectangle((0, 0),(0, 0));
        }

        int ix1 = Math.Max(px, r.px);
        int iy1 = Math.Max(py, r.py);
        int ix2 = Math.Min(qx, r.qx);
        int iy2 = Math.Min(qy, r.qy);

        return new Rectangle((ix1, iy1), (ix2, iy2));

    }


}