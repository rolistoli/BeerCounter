namespace BeerCounter.App.Services;

public static class ApiDefaults
{
    public static string BaseUrl
    {
        get
        {
#if ANDROID
            return "http://10.0.2.2:5066";
#else
            return "http://localhost:5066";
#endif
        }
    }
}
