using System;
using System.Globalization;
using BugfixLab;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
foreach (Case item in Enum.GetValues<Case>())
{
    var before = Lab.Run(item, false);
    var after = Lab.Run(item, true);
    Assert(!before.Pass && after.Pass, item.ToString());
    Console.WriteLine($"{item},{before.Actual:0.###},{after.Actual:0.###},{after.Expected:0.###},{after.Unit}");
}

Assert(Math.Abs(Lab.Integrate(5, 2, 73, true) - 10) < .001f, "movement at 73 frames");
Assert(!Lab.JumpOnLanding(0.5f, 1, .12f, true), "stale input");
Assert(!Lab.JumpOnLanding(1.1f, 1, .12f, true), "future input");
Assert(Math.Abs(Lab.CameraStep(1.1f, 1, 3, .1f, true) - 1) < .001f, "negative direction");
Assert(Lab.ApplyDamage(10, 4, true) == 6, "ordinary damage");
Assert(new Pickup().Collect(true) == 1, "new pickup");
Console.WriteLine("PASS: 5 before/after comparisons and 6 edge checks.");

static void Assert(bool condition, string name)
{
    if (!condition) throw new Exception(name);
}
