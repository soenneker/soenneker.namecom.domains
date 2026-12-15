using System.Text.Json;
using System.Text.Json.Serialization;
using Soenneker.NameCom.Domains.Requests;
using Soenneker.NameCom.Domains.Responses;
using Soenneker.NameCom.Domains.Dtos;

namespace Soenneker.NameCom.Domains;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, GenerationMode = JsonSourceGenerationMode.Metadata,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, ReadCommentHandling = JsonCommentHandling.Skip, UseStringEnumConverter = true)]
[JsonSerializable(typeof(ListDomainsResponse))]
[JsonSerializable(typeof(NameComDomain))]
[JsonSerializable(typeof(CreateDomainRequest))]
[JsonSerializable(typeof(CreateDomainResponse))]
[JsonSerializable(typeof(RenewDomainRequest))]
[JsonSerializable(typeof(RenewDomainResponse))]
[JsonSerializable(typeof(GetDomainPricingResponse))]
[JsonSerializable(typeof(GetAuthCodeResponse))]
[JsonSerializable(typeof(PurchasePrivacyRequest))]
[JsonSerializable(typeof(PurchasePrivacyResponse))]
[JsonSerializable(typeof(SetNameserversRequest))]
[JsonSerializable(typeof(SetContactsRequest))]
[JsonSerializable(typeof(CheckAvailabilityRequest))]
[JsonSerializable(typeof(CheckAvailabilityResponse))]
[JsonSerializable(typeof(SearchRequest))]
[JsonSerializable(typeof(SearchResponse))]
internal partial class NameComHttpJsonContext : JsonSerializerContext
{
}
