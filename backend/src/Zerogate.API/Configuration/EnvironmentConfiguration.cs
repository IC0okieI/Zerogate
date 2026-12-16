using DotNetEnv;

namespace Zerogate.API.Configuration
{
    public static class EnvironmentConfiguration
    {
        public static void Load(IConfiguration configuration)
        {
            var envFilePath = configuration["EnvFilePath"];

            if (!string.IsNullOrWhiteSpace(envFilePath))
            {
                Env.Load(envFilePath);
            }
        }
    }
}