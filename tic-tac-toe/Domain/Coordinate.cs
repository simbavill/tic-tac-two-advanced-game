namespace Domain;

public class Coordinate
{
    public Coordinate() { }
    
    public Coordinate(int x, int y)
    {
        X = x;
        Y = y;
    }
    
    public int X { get; set; }
    public int Y { get; set; } 

    public void SetCoordinates(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool Equals(Coordinate otherCoord)
    {
        return otherCoord.X == X && otherCoord.Y == Y;
    }

    public override string ToString()
    {
        return $"C({X};{Y})";
    }
}