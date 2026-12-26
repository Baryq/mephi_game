using UnityEditor;

public sealed class PropTextureImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/Props/Textures/") || !assetPath.EndsWith("_Normal.png")) return;
        var importer=(TextureImporter)assetImporter;
        importer.textureType=TextureImporterType.NormalMap;
        importer.convertToNormalmap=false;
    }
}
