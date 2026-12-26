using UnityEditor;

public sealed class InstrumentImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/Hud/")) return;
        var importer=(TextureImporter)assetImporter;
        importer.wrapMode=UnityEngine.TextureWrapMode.Clamp;
        importer.npotScale=TextureImporterNPOTScale.None;
        importer.alphaIsTransparency=true;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled=!assetPath.Contains("Fade") && !assetPath.Contains("Grain");
    }
}
