namespace Shapes;

public class Circle : Shape
{
    private float _radius;

    public Circle(string color, float radius) : base(color)
    {
        _radius = radius;
    }

    public float GetRadius()
    {
        return _radius;
    }

    public void SetRadius(float radius)
    {
        _radius = radius;
    }

    public override float GetArea()
    {
        return MathF.PI * _radius * _radius;
    }
}