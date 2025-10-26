using Microsoft.Extensions.Options;

public static class ServiceCollectionExtensions  
{  
    public static void AddOptionsWithValidation<TOptions, TValidator>(this IServiceCollection self, string configurationSection)  
        where TOptions : class  
        where TValidator : class, IValidateOptions<TOptions>  
    {  
        self  
            .AddOptions<TOptions>()  
            .BindConfiguration(configurationSection)  
            .ValidateOnStart();  
        self.AddSingleton<IValidateOptions<TOptions>, TValidator>();  
    }  
}