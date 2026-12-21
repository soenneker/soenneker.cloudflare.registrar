using System;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.Cloudflare.Registrar.Tests;

public sealed class RequestPathTests
{
    [Test]
    public void Builders_preserve_the_configured_base_url_and_path_parameters()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider()) { BaseUrl = "https://example.invalid/custom" };

        Uri registrar = CloudflareRegistrarUtil.BuildRegistrar(adapter, "acc").Registrations.ToGetRequestInformation().URI;
        if (registrar.AbsoluteUri != "https://example.invalid/custom/accounts/acc/registrar/registrations")
            throw new InvalidOperationException($"Unexpected request URI {registrar}");
    }
}
