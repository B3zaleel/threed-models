using System.Numerics;

namespace ThreeDModels.Format.U3d.DataBlocks.Shared;

public class Projection
{
    public required float FieldOfView { get; set; }
    public required float OrthographicHeight { get; set; }
    public required Vector3 Vector { get; set; }
}
