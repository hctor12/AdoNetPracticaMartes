using Microsoft.Extensions.Configuration;

namespace AdoNetPracticaMartes.Helpers
{
    public class HelperConfig
    {
        public static IConfigurationRoot GetConfiguration()
        {
            ConfigurationBuilder builder = new ConfigurationBuilder();
            builder.SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", false, true);
            IConfigurationRoot configuration = builder.Build();
            return configuration;
        }
    }
}
