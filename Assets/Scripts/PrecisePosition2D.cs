using UnityEngine;

// Unity transforms use floats. Keep sub-unit movement when the encounter is
// several million world units away from the Solar System origin.
public struct PrecisePosition2D
{
    public double X { get; private set; }
    public double Y { get; private set; }

    public PrecisePosition2D(Vector3 position)
    {
        X = position.x;
        Y = position.y;
    }

    public void Move(Vector2 velocity, float deltaTime)
    {
        X += (double)velocity.x * deltaTime;
        Y += (double)velocity.y * deltaTime;
    }

    public Vector2 DeltaTo(PrecisePosition2D other)
    {
        return new Vector2((float)(other.X - X), (float)(other.Y - Y));
    }

    public void Follow(PrecisePosition2D target, float fraction)
    {
        X += (target.X - X) * fraction;
        Y += (target.Y - Y) * fraction;
    }

    public void ApplyTo(Transform target)
    {
        Vector3 position = target.position;
        position.x = (float)X;
        position.y = (float)Y;
        target.position = position;
    }
}
