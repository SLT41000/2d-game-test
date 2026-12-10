using UnityEditor;
public sealed class SettingsCaptionImport : AssetPostprocessor {
    void OnPreprocessTexture() {
        if(!assetPath.StartsWith("Assets/Emberwatch/Resources/Emberwatch/SettingsText/"))return;
        var importer=(TextureImporter)assetImporter;
        importer.npotScale=TextureImporterNPOTScale.None;
        importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency=true;
    }
}
