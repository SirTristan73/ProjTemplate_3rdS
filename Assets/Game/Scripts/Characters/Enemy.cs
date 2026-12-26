using UnityEngine;

// Ворог: заготовка, поки що просто йде вправо
public class Enemy : Character
{
    protected override void TickAI(float deltaTime)
    {
        // Додай сюди поведінку ворога
    }

    protected override void TickPhysics(float fixedDeltaTime)
    {
        Move(Vector2.right);
    }
}
