using System;

public sealed class CameraLead
{
    private float offset = 3f, target = 3f;

    public float Step(float velocity, float seconds)
    {
        if (Math.Abs(velocity) > .1f) target = velocity > 0 ? 3f : -3f;
        float step = 9f * seconds;
        offset += Math.Max(-step, Math.Min(step, target - offset));
        return offset;
    }
}
