using UnityEditor;

public sealed class SurfaceImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(assetPath.Contains("/Resources/Surfaces/") && assetPath.EndsWith("_normal.jpg"))
        {
            var importer=(TextureImporter)assetImporter;
            importer.textureType=TextureImporterType.NormalMap;
        }
    }
}
