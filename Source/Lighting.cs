using System;
internal static class Lighting {
    internal static double Fade(double x) {
        x=Math.Max(0,Math.Min(1,x));return x*x*(3-2*x);
    }
    // Local solar altitude in degrees. Surface shadows are not ray-traced.
    internal static double Night(double sun,double height) {
        return Fade(-sun/6)*Fade((20000-height)/15000);
    }
    internal static double Earth(double elevation,double phaseCos) {
        double angle=Math.Acos(Math.Max(-1,Math.Min(1,phaseCos)));
        return Fade(elevation/8)*(Math.Sin(angle)+(Math.PI-angle)*Math.Cos(angle))/Math.PI;
    }
    internal static double Gain(double earth,bool assist) {
        return assist ? 0.48+0.52*earth : earth;
    }
}
