//Create a structure named “Point” and 2 data members: X and Y coordinate.
//Declare 2 points: P1 and P2. Determine if P2 is to the right or left of P1 or on same axis , by comparing the x xoordinates. 
//( if p1.x is more than p2.x , it is to the right )


// create 


Point p1 = new Point();
Point p2 = new Point();
p1.x = 15;
p1.y = 10;
p2.y = 10;
p2.x = 10;
Console.WriteLine(ComparePoints(p1, p2));
static string ComparePoints(Point p1, Point p2)
{
    if(p1.x > p2.x)
    {
        return "p1 is to the right of p2"; // p1 is to the right of p2
    }
    else if(p1.x < p2.x)
    {
        return "p1 is to the left of p2"; // p1 is to the left of p2
    }
    else
    {
        return "p1 and p2 are on the same vertical axis"; // p1 and p2 are on the same vertical axis
    }
}

   

public class Point

{
    public double x { get; set; }
    public double y { get; set; }
    
}

