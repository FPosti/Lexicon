using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace MovieApi.OpenApi;

// När en klass läses från URL:en, till exempel PagingParameters, får alla dess fält annars samma text i Swagger.
// Här får varje fält i stället texten från sin egen <summary>.
internal sealed class QueryParameterDescriptionTransformer : IOpenApiOperationTransformer
{
    private readonly IReadOnlyDictionary<string, string> _summaries;

    public QueryParameterDescriptionTransformer(string xmlPath)
    {
        // Egenskaper har namn som "P:Movie.Core.DTOs.PagingParameters.Page" i XML-filen.
        _summaries = XDocument.Load(xmlPath)
            .Descendants("member")
            .Where(member => member.Attribute("name")?.Value.StartsWith("P:") == true && member.Element("summary") is not null)
            .ToDictionary(member => member.Attribute("name")!.Value, member => member.Element("summary")!.Value.Trim());
    }

    public Task TransformAsync(
        OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        foreach (var description in context.Description.ParameterDescriptions)
        {
            var parameter = operation.Parameters?.FirstOrDefault(p => p.Name == description.Name);
            if (parameter is not null && FindSummary(description.ModelMetadata) is { } summary)
            {
                parameter.Description = summary;
            }
        }

        return Task.CompletedTask;
    }

    private string? FindSummary(ModelMetadata? metadata)
    {
        if (metadata?.ContainerType is null || metadata.PropertyName is null)
        {
            return null;
        }

        // Page och PageSize ärvs, så texten finns hos klassen där egenskapen är skriven.
        var declaringType = metadata.ContainerType.GetProperty(metadata.PropertyName)?.DeclaringType;
        return _summaries.GetValueOrDefault($"P:{declaringType?.FullName}.{metadata.PropertyName}");
    }
}
