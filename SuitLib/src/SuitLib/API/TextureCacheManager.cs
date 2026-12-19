using SuitLib.TextureManagement;

namespace SuitLib.API;

public static class TextureCacheManager
{
    public static void RequestTextureCacheReset()
    {
        PlayerTextureManager.InitializeAllSuitInfosAsync();
    }

    public static void ForceTextureCacheReset()
    {
        CacheHoldManager.ClearAllHolds();
        PlayerTextureManager.CancelAsyncTextureSetup();
        PlayerTextureManager.InitializeVanillaTextures();
    }
}
