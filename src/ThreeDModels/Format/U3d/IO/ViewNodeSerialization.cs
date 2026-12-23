using ThreeDModels.Format.U3d.DataBlocks;
using ThreeDModels.Format.U3d.DataBlocks.Shared;
using ThreeDModels.Format.U3d.Enums;

namespace ThreeDModels.Format.U3d.IO;

public class ViewNodeSerialization
{
    public static DataBlock Read(U3dReader u3dReader, U3dContext u3dContext)
    {
        var name = u3dReader.ReadString();
        var parentNodeCount = u3dReader.ReadU32();
        var parentNodeData = new List<NodeReference>((int)parentNodeCount);

        for (int i = 0; i < parentNodeCount; i++)
        {
            var nodeName = u3dReader.ReadString();
            var transformation = u3dReader.ReadMatrix();

            parentNodeData.Add(new NodeReference()
            {
                Name = nodeName,
                Transformation = transformation
            });
        }
        var resourceName = u3dReader.ReadString();
        var attributes = u3dReader.ReadU32();
        var clipping = new Clipping()
        {
            Near = u3dReader.ReadF32(),
            Far = u3dReader.ReadF32(),
        };
        float fov = 0f;
        float orthographicHeight = 0f;
        System.Numerics.Vector3 projectionVector = new(0f);
        if ((attributes & (uint)ViewNodeAttributes.Default) == (uint)ViewNodeAttributes.Default)
        {
            fov = u3dReader.ReadF32();
        }
        if ((attributes & (uint)ViewNodeAttributes.OrthographicProjection) == (uint)ViewNodeAttributes.OrthographicProjection)
        {
            orthographicHeight = u3dReader.ReadF32();
        }
        if ((attributes & (uint)ViewNodeAttributes.OnePointPerspectiveProjection) == (uint)ViewNodeAttributes.OnePointPerspectiveProjection
            || (attributes & (uint)ViewNodeAttributes.TwoPointPerspectiveProjection) == (uint)ViewNodeAttributes.TwoPointPerspectiveProjection)
        {
            projectionVector = new System.Numerics.Vector3()
            {
                X = u3dReader.ReadF32(),
                Y = u3dReader.ReadF32(),
                Z = u3dReader.ReadF32(),
            };
        }
        var projection = new Projection()
        {
            FieldOfView = fov,
            OrthographicHeight = orthographicHeight,
            Vector = projectionVector,
        };
        var viewport = new Viewport()
        {
            Width = u3dReader.ReadF32(),
            Height = u3dReader.ReadF32(),
            HorizontalPosition = u3dReader.ReadF32(),
            VerticalPosition = u3dReader.ReadF32(),
        };
        var backdropCount = u3dReader.ReadU32();
        var backdropProperties = new List<TextureResource>((int)backdropCount);
        for (int i = 0; i < backdropCount; i++)
        {
            var textureName = u3dReader.ReadString();
            var textureBlend = u3dReader.ReadF32();
            var rotation = u3dReader.ReadF32();
            var locationX = u3dReader.ReadF32();
            var locationY = u3dReader.ReadF32();
            var registrationPointX = u3dReader.ReadI32();
            var registrationPointY = u3dReader.ReadI32();
            var scaleX = u3dReader.ReadF32();
            var scaleY = u3dReader.ReadF32();

            backdropProperties.Add(new TextureResource()
            {
                Name = textureName,
                Blend = textureBlend,
                Rotation = rotation,
                LocationX = locationX,
                LocationY = locationY,
                RegistrationPointX = registrationPointX,
                RegistrationPointY = registrationPointY,
                ScaleX = scaleX,
                ScaleY = scaleY,
            });
        }

        var overlayCount = u3dReader.ReadU32();
        var overlayProperties = new List<TextureResource>((int)overlayCount);
        for (int i = 0; i < overlayCount; i++)
        {
            var textureName = u3dReader.ReadString();
            var textureBlend = u3dReader.ReadF32();
            var rotation = u3dReader.ReadF32();
            var locationX = u3dReader.ReadF32();
            var locationY = u3dReader.ReadF32();
            var registrationPointX = u3dReader.ReadI32();
            var registrationPointY = u3dReader.ReadI32();
            var scaleX = u3dReader.ReadF32();
            var scaleY = u3dReader.ReadF32();

            overlayProperties.Add(new TextureResource()
            {
                Name = textureName,
                Blend = textureBlend,
                Rotation = rotation,
                LocationX = locationX,
                LocationY = locationY,
                RegistrationPointX = registrationPointX,
                RegistrationPointY = registrationPointY,
                ScaleX = scaleX,
                ScaleY = scaleY,
            });
        }

        return new ViewNode()
        {
            Name = name,
            ParentNodeData = parentNodeData,
            ResourceName = resourceName,
            Attributes = attributes,
            Clipping = clipping,
            Projection = projection,
            Viewport = viewport,
            BackdropProperties = backdropProperties,
            OverlayProperties = overlayProperties,
        };
    }

    public static void Write(DataBlock dataBlock, U3dWriter u3dWriter)
    {
        if (dataBlock is not ViewNode viewNode)
        {
            throw new InvalidOperationException($"Can only write a type of {nameof(ViewNode)}");
        }
        u3dWriter.WriteString(viewNode.Name);
        u3dWriter.WriteU32((UInt32)viewNode.ParentNodeData.Count);
        foreach (var parentNode in viewNode.ParentNodeData)
        {
            u3dWriter.WriteString(parentNode.Name);
            u3dWriter.WriteMatrix(parentNode.Transformation);
        }
        u3dWriter.WriteString(viewNode.ResourceName);
        u3dWriter.WriteU32(viewNode.Attributes);
        u3dWriter.WriteF32(viewNode.Clipping.Near);
        u3dWriter.WriteF32(viewNode.Clipping.Far);
        if ((viewNode.Attributes & (uint)ViewNodeAttributes.Default) == (uint)ViewNodeAttributes.Default)
        {
            u3dWriter.WriteF32(viewNode.Projection.FieldOfView);
        }
        if ((viewNode.Attributes & (uint)ViewNodeAttributes.OrthographicProjection) == (uint)ViewNodeAttributes.OrthographicProjection)
        {
            u3dWriter.WriteF32(viewNode.Projection.OrthographicHeight);
        }
        if ((viewNode.Attributes & (uint)ViewNodeAttributes.OnePointPerspectiveProjection) == (uint)ViewNodeAttributes.OnePointPerspectiveProjection
            || (viewNode.Attributes & (uint)ViewNodeAttributes.TwoPointPerspectiveProjection) == (uint)ViewNodeAttributes.TwoPointPerspectiveProjection)
        {
            u3dWriter.WriteF32(viewNode.Projection.Vector.X);
            u3dWriter.WriteF32(viewNode.Projection.Vector.Y);
            u3dWriter.WriteF32(viewNode.Projection.Vector.Z);
        }
        u3dWriter.WriteF32(viewNode.Viewport.Width);
        u3dWriter.WriteF32(viewNode.Viewport.Height);
        u3dWriter.WriteF32(viewNode.Viewport.HorizontalPosition);
        u3dWriter.WriteF32(viewNode.Viewport.VerticalPosition);
        u3dWriter.WriteU32((UInt32)viewNode.BackdropProperties.Count);
        foreach (var backdropProperty in viewNode.BackdropProperties)
        {
            u3dWriter.WriteString(backdropProperty.Name);
            u3dWriter.WriteF32(backdropProperty.Blend);
            u3dWriter.WriteF32(backdropProperty.Rotation);
            u3dWriter.WriteF32(backdropProperty.LocationX);
            u3dWriter.WriteF32(backdropProperty.LocationY);
            u3dWriter.WriteF32(backdropProperty.RegistrationPointX);
            u3dWriter.WriteF32(backdropProperty.RegistrationPointY);
            u3dWriter.WriteF32(backdropProperty.ScaleX);
            u3dWriter.WriteF32(backdropProperty.ScaleY);
        }
        u3dWriter.WriteU32((UInt32)viewNode.OverlayProperties.Count);
        foreach (var overlayProperty in viewNode.OverlayProperties)
        {
            u3dWriter.WriteString(overlayProperty.Name);
            u3dWriter.WriteF32(overlayProperty.Blend);
            u3dWriter.WriteF32(overlayProperty.Rotation);
            u3dWriter.WriteF32(overlayProperty.LocationX);
            u3dWriter.WriteF32(overlayProperty.LocationY);
            u3dWriter.WriteF32(overlayProperty.RegistrationPointX);
            u3dWriter.WriteF32(overlayProperty.RegistrationPointY);
            u3dWriter.WriteF32(overlayProperty.ScaleX);
            u3dWriter.WriteF32(overlayProperty.ScaleY);
        }
    }
}
