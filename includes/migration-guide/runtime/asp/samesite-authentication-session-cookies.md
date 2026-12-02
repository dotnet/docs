---
ms.topic: include
ai-usage: ai-assisted
---

### ASP.NET SameSite behavior for forms authentication and session state cookies

#### Details

.NET Framework 4.x releases are in-place updates, so all ASP.NET apps that run on .NET Framework 4.x on a machine share the same `System.Web.dll`, regardless of their `targetFramework`. On .NET Framework 4.7.2 or later with the December 2019 .NET Framework SameSite servicing update (previewed in the November 2019 Preview of Quality Rollup) or any later cumulative update, including every .NET Framework 4.8.1 release, the `Set-Cookie` response headers that your application emits can change, even when the application still targets an earlier .NET Framework version (such as `<httpRuntime targetFramework="4.5.2" />`).

Specifically, these servicing updates change the default `SameSite` value from `None` to `Lax`, so ASP.NET adds `SameSite=Lax` by default to the `Set-Cookie` headers for both:

- **Forms authentication cookies** (named `.ASPXAUTH` by default), configured through the `cookieSameSite` attribute on `<forms>` (<xref:System.Web.Configuration.FormsAuthenticationConfiguration.CookieSameSite?displayProperty=nameWithType> and <xref:System.Web.Security.FormsAuthentication.CookieSameSite?displayProperty=nameWithType>).
- **Session state cookies** (named `ASP.NET_SessionId` by default), configured through the `cookieSameSite` attribute on `<sessionState>` (<xref:System.Web.Configuration.SessionStateSection.CookieSameSite?displayProperty=nameWithType>).

Earlier .NET Framework runtimes, including the initial .NET Framework 4.7.2 and 4.8 releases without these servicing updates, omitted the `SameSite` attribute on these cookies. Because this behavior depends on the installed .NET Framework runtime and its servicing level rather than solely on the application's target framework, an app with an unchanged target such as .NET Framework 4.5.2 can still emit `SameSite=Lax` after you install a serviced .NET Framework 4.8.

In addition, the installed runtime and its servicing level change the default and how ASP.NET handles <xref:System.Web.SameSiteMode.None?displayProperty=nameWithType>:

| Installed runtime | Forms/session default | `None` emits |
|:------------------|:----------------------|:-------------|
| .NET Framework 4.x earlier than 4.7.2 | No attribute (no `SameSite` support) | n/a |
| .NET Framework 4.7.2 or 4.8 before the December 2019 update | No attribute | No attribute |
| .NET Framework 4.7.2 or 4.8 with the December 2019 or later updates, and all .NET Framework 4.8.1 releases | `SameSite=Lax` | `SameSite=None` |

This distinction affects client compatibility:

- **Modern browsers** reject cookies that emit `SameSite=None` unless the cookie also includes the `Secure` attribute (HTTPS). Chromium-based browsers, such as Chrome and Edge, also treat a cookie without a `SameSite` attribute as `SameSite=Lax`, so omitting the attribute doesn't restore cross-site behavior in those browsers. With `Lax`, browsers don't send the cookies on cross-site POSTs (such as OpenID Connect or WS-Federation `form_post` responses and returns from payment providers) or in cross-site iframes.
- **Older clients** that implemented the 2016 `SameSite` draft (such as Safari on iOS 12 and some earlier versions of Chrome and Safari) treat an explicit `SameSite=None` value as `SameSite=Strict` or reject the cookie. A `cookieSameSite="None"` workaround that omitted the attribute on an unpatched .NET Framework 4.8 installation begins to emit `SameSite=None` after you install servicing updates and can break those older clients.

#### Suggestion

To configure `SameSite` cookie behavior in a supported way, retarget your application to .NET Framework 4.7.2 or later (for example, `<httpRuntime targetFramework="4.8" />`) and install the December 2019 or later .NET Framework servicing updates. ASP.NET does not support `SameSite` configuration attributes in apps that target .NET Framework versions earlier than 4.7.2.

In *web.config*, configure forms authentication and session state separately through their respective `cookieSameSite` attributes:

```xml
<configuration>
  <system.web>
    <authentication mode="Forms">
      <forms cookieSameSite="Lax" />
    </authentication>
    <sessionState cookieSameSite="Lax" />
  </system.web>
</configuration>
```

When your application requires cross-site cookies on patched runtimes, set `cookieSameSite="None"` and mark the cookies `Secure`, because modern browsers reject `SameSite=None` cookies that aren't `Secure`. For the forms authentication cookie, set `requireSSL="true"` on `<forms>`. For the session state cookie, set `requireSSL="true"` on `<httpCookies>`, because `<sessionState>` doesn't have a `requireSSL` attribute.

To omit the `SameSite` attribute on patched runtimes (for example, to support incompatible older clients):

- In *web.config*, the `"Unspecified"` value is only supported on `<httpCookies sameSite="Unspecified" />` (<xref:System.Web.Configuration.HttpCookiesSection.SameSite?displayProperty=nameWithType>). The `cookieSameSite` attributes on `<forms>` and `<sessionState>` do not support `"Unspecified"`.
- To omit the `SameSite` attribute on forms authentication or session state cookies—or conditionally for incompatible user agents—set <xref:System.Web.HttpCookie.SameSite?displayProperty=nameWithType> to `(SameSiteMode)(-1)` in code.
- As a temporary mitigation on patched runtimes, set `cookieSameSite="None"` on both `<forms>` and `<sessionState>`, and add `<add key="aspnet:SuppressSameSiteNone" value="true" />` under `<appSettings>`. This switch only suppresses an emitted `SameSite=None`, so ASP.NET then omits the `SameSite` attribute from these cookies. With `cookieSameSite="Lax"`, as in the earlier example, the cookies still emit `SameSite=Lax`.

For more information about `SameSite` support, servicing updates, and browser-compatibility guidance, see:

- [What's new in .NET Framework 4.7.2 (ASP.NET)](~/docs/framework/whats-new/index.md#asp-net472)
- [Work with SameSite cookies in ASP.NET](/aspnet/samesite/system-web-samesite)
- [KB articles that support SameSite in .NET Framework](/aspnet/samesite/kbs-samesite)

| Name    | Value   |
|:--------|:--------|
| Scope   | Minor   |
| Version | 4.8     |
| Type    | Runtime |

#### Affected APIs

- <xref:System.Web.Configuration.FormsAuthenticationConfiguration.CookieSameSite?displayProperty=nameWithType>
- <xref:System.Web.Configuration.HttpCookiesSection.SameSite?displayProperty=nameWithType>
- <xref:System.Web.Configuration.SessionStateSection.CookieSameSite?displayProperty=nameWithType>
- <xref:System.Web.HttpCookie.SameSite?displayProperty=nameWithType>
- <xref:System.Web.SameSiteMode?displayProperty=nameWithType>
- <xref:System.Web.Security.FormsAuthentication.CookieSameSite?displayProperty=nameWithType>
