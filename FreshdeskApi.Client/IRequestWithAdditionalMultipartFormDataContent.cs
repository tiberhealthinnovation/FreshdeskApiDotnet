using System.Collections.Generic;
using System.Net.Http;

namespace FreshdeskApi.Client;

public interface IRequestWithAdditionalMultipartFormDataContent
{
    public IEnumerable<(HttpContent HttpContent, string Name)> GetAdditionalMultipartFormDataContent();
}
