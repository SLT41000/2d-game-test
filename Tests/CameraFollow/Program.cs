using System;
using System.Reflection;
class Check {
    static void Main() {
        var type = Assembly.GetExecutingAssembly().GetType("CameraLead");
        if (type == null) throw new Exception("No directional camera lead controller");
        dynamic lead = Activator.CreateInstance(type);
        float first = lead.Step(-8f, .016f);
        if (!(first < 3 && first > 0)) throw new Exception("Camera must turn gradually");
        if (lead.Step(-8f, 1f) != -3f || lead.Step(0f, 1f) != -3f) throw new Exception("Left lead must settle and hold at rest");
        if (lead.Step(8f, 1f) != 3f) throw new Exception("Right lead must recover");
        Console.WriteLine("PASS: gradual reversal, left lead, idle hold, right lead");
    }
}
