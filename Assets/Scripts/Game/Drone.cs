public struct Drone
{
    public float x;
    public float z;
    public float phase;
    public UnitColour colour;
    public float slot; // place in its rank, from the rank's middle
    public float glow; // seconds left of the ring's flash
    public float spread; // drawn this far from x just after a gate made it, easing to 0
}
