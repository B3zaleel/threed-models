namespace ThreeDModels.Format.U3d.Enums;

public enum NameCollisionPolicy : byte
{
    /// <summary>
    /// Replace existing object with the new object from external file.
    /// </summary>
    Replace = 0,
    /// <summary>
    /// Discard the new object from external file.
    /// </summary>
    Discard = 1,
    /// <summary>
    /// Prepend scope name to object name for all objects from the external file.
    /// </summary>
    PrependScopeToAll = 2,
    /// <summary>
    /// Prepend scope name to new object name if there is a collision
    /// </summary>
    PrependScope = 3,
    /// <summary>
    /// Append instance number to new object name if there is a collision.
    /// </summary>
    AppendInstanceNumber = 4,
}
