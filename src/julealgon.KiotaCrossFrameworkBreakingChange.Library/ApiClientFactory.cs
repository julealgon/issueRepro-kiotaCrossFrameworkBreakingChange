using ApiSdk;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace julealgon.KiotaCrossFrameworkBreakingChange.Library;

internal sealed class ApiClientFactory(HttpClient httpClient)
{
    public ApiClient Create() => new(
        requestAdapter: new HttpClientRequestAdapter(
            authenticationProvider: new AnonymousAuthenticationProvider(),
            httpClient: httpClient));
}
