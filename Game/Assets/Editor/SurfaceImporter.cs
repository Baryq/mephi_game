using UnityEditor;

public sealed class SurfaceImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(assetPath.Contains("/Resources/Surfaces/") && assetPath.Contains("_normal."))
        {
            var importer=(TextureImporter)assetImporter;
            importer.textureType=TextureImporterType.NormalMap;
        }
    }
}
