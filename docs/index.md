---
layout: home

hero:
  name: "MonadicSharp"
  text: "Railway-Oriented Programming"
  tagline: "Compose fallible operations with explicit errors. MonadicSharp 1.6.0 targets .NET 8, 10, and 11."
  image:
    src: /logo.svg
    alt: MonadicSharp
  actions:
    - theme: brand
      text: Get Started →
      link: /getting-started
    - theme: alt
      text: Core Types
      link: /core/result
    - theme: alt
      text: Try the Playground
      link: https://danny4897.github.io/MonadicSharp/playground.html
    - theme: alt
      text: Browse the FAQ
      link: https://danny4897.github.io/MonadicSharp/ask.html
    - theme: alt
      text: GitHub
      link: https://github.com/Danny4897/MonadicSharp

features:
  - icon: 🛤️
    title: Result<T>
    details: Success or failure, never both. Chain operations with Bind, transform values with Map, unwrap at the boundary with Match. Errors propagate automatically — no boilerplate.
    link: /core/result
    linkText: Learn more
  - icon: ❓
    title: Option<T>
    details: Express absence explicitly at an API boundary. Compose optional values with Map and Bind, or supply a fallback with GetValueOrDefault.
    link: /core/option
    linkText: Learn more
  - icon: 🔴
    title: Structured Errors
    details: Semantic, HTTP-mappable errors. Error.NotFound → 404. Error.Validation → 400. Compose sub-errors, attach metadata, chain inner errors.
    link: /core/error
    linkText: Learn more
  - icon: ⚡
    title: Async-first Pipelines
    details: Full Task<Result<T>> support. Bind and Map work transparently with async operations. PipelineBuilder for fluent, readable chains.
    link: /pipelines
    linkText: Learn more
  - icon: 📦
    title: Incremental Adoption
    details: Add the Core package one boundary at a time, without LanguageExt. EF Core dependencies follow the target framework.
  - icon: 🤖
    title: AI Code Assistants
    details: Use repository instructions and indexed documentation to give coding assistants concrete MonadicSharp conventions and API examples.
    link: /templates
    linkText: Setup guide
---

<div class="vp-doc" style="max-width:960px;margin:0 auto;padding:4rem 1.5rem">

<div class="nuget-badges">
  <a href="https://www.nuget.org/packages/MonadicSharp/" target="_blank"><img src="https://img.shields.io/nuget/v/MonadicSharp.svg" alt="NuGet Version" /></a>
  <a href="https://www.nuget.org/packages/MonadicSharp/" target="_blank"><img src="https://img.shields.io/nuget/dt/MonadicSharp.svg" alt="NuGet Downloads" /></a>
  <a href="https://github.com/Danny4897/MonadicSharp/actions/workflows/ci.yml" target="_blank"><img src="https://github.com/Danny4897/MonadicSharp/actions/workflows/ci.yml/badge.svg" alt="CI" /></a>
  <img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="MIT License" />
  <img src="https://img.shields.io/badge/.NET-8%20%7C%2010%20%7C%2011-purple.svg" alt=".NET 8, 10, and 11" />
</div>

## What's new in 1.6.0

[NuGet package](https://www.nuget.org/packages/MonadicSharp/1.6.0) · [GitHub release](https://github.com/Danny4897/MonadicSharp/releases/tag/v1.6.0) · [Before and after](https://github.com/Danny4897/MonadicSharp/blob/main/README.md#whats-new-in-160)

- **Three targets:** Core targets `net8.0`, `net10.0`, and `net11.0`. EF Core dependencies follow the target. Companion packages have their own versions and targets.
- **Opt-in C# 15 matching (.NET 11):** `ToCases()` adapts `Result<T>` to a closed hierarchy and `Option<T>` / `Either<TLeft, TRight>` to native unions. When switching over a native union, include a `null` arm for its uninitialized default. Existing pipelines can keep using `Match`, `Bind`, and `Map` on all three targets.
- **Cancellation:** The new token-aware `Try.ExecuteAsync` overload forwards the caller's token and preserves caller-requested cancellation. Other callback exceptions still become failed results. Existing overloads are unchanged.

```bash
dotnet add package MonadicSharp --version 1.6.0
```

## Explore MonadicSharp

<div class="ecosystem-grid">
  <a class="eco-card" href="https://danny4897.github.io/MonadicSharp/playground.html" target="_blank" rel="noopener">
    <div class="eco-card-header" style="background:#4f46e5">Interactive playground</div>
    <div class="eco-card-body"><strong>Change the inputs, follow the result</strong><p>Run a guided HTTP scenario and see which steps run, where the pipeline stops, and how the outcome maps back to HTTP.</p></div>
  </a>
  <a class="eco-card" href="https://danny4897.github.io/MonadicSharp/ask.html" target="_blank" rel="noopener">
    <div class="eco-card-header" style="background:#2563eb">Source-backed FAQ</div>
    <div class="eco-card-body"><strong>Search documented answers</strong><p>Browse a static collection of answers with links to the source documentation. This is not a live chatbot or a live Context7 query.</p></div>
  </a>
</div>

## Before vs After

The same operation — one with exceptions, one with Railway-Oriented Programming:

<div class="home-comparison">
<div>

```csharp
// Exception-driven: contract invisible to callers
public User CreateUser(string name, string email)
{
    if (string.IsNullOrWhiteSpace(name))
        throw new ValidationException("Name required");

    if (!email.Contains('@'))
        throw new ValidationException("Invalid email");

    var existing = _db.Users
        .FirstOrDefault(u => u.Email == email);
    if (existing != null)
        throw new ConflictException("Email taken");

    return _db.Save(new User(name, email));
}
// A caller that handles these exceptions needs to know what can be thrown.
```

</div>
<div>

```csharp
// Railway-Oriented: contract explicit in the return type
public Result<User> CreateUser(string name, string email) =>
    ValidateName(name)
        .Bind(_ => ValidateEmail(email))
        .Bind(_ => CheckEmailNotTaken(email))
        .Map(_ => new User(name, email))
        .Bind(SaveUser); // SaveUser returns Result<User>

// The signature tells the truth.
// Expected failures propagate as Result values.
// Compose at the controller with Match:
return result.Match(
    onSuccess: user  => Ok(user),
    onFailure: error => error.Type switch {
        ErrorType.Validation => BadRequest(error.Message),
        ErrorType.Conflict   => Conflict(error.Message),
        _                    => Problem(error.Message)
    });
```

</div>
</div>

## Ecosystem

MonadicSharp is a family of focused packages — use only what you need.

<div class="ecosystem-grid">

<a class="eco-card" href="/MonadicSharp/framework/">
  <div class="eco-card-header" style="background:#4f46e5">Framework</div>
  <div class="eco-card-body">
    <strong>MonadicSharp.Framework</strong>
    <p>Enterprise AI agent infrastructure — Agents, Security, Telemetry, Http, Persistence, Caching in one meta-package.</p>
    <span class="eco-tag">meta-package</span>
  </div>
</a>

<a class="eco-card" href="/MonadicSharp/ai/">
  <div class="eco-card-header" style="background:#2563eb">AI</div>
  <div class="eco-card-body">
    <strong>MonadicSharp.AI</strong>
    <p>Typed LLM errors, retry with backoff, agent pipeline tracing, structured output validation, streaming.</p>
    <span class="eco-tag">nuget</span>
  </div>
</a>

<a class="eco-card" href="/MonadicSharp/recovery/">
  <div class="eco-card-header" style="background:#d97706">Recovery</div>
  <div class="eco-card-body">
    <strong>MonadicSharp.Recovery</strong>
    <p>Self-healing pipelines. RescueAsync and StartFixBranchAsync bring failed operations back to the green track.</p>
    <span class="eco-tag">nuget</span>
  </div>
</a>

<a class="eco-card" href="/MonadicSharp/azure/">
  <div class="eco-card-header" style="background:#0078d4">Azure</div>
  <div class="eco-card-body">
    <strong>MonadicSharp.Azure</strong>
    <p>Railway-Oriented wrappers for CosmosDB, Service Bus, Blob, Key Vault, Azure OpenAI — every call returns Result&lt;T&gt;.</p>
    <span class="eco-tag">nuget</span>
  </div>
</a>

<a class="eco-card" href="/MonadicSharp/di/">
  <div class="eco-card-header" style="background:#0d9488">DI</div>
  <div class="eco-card-body">
    <strong>MonadicSharp.DI</strong>
    <p>Lightweight functional mediator. CQRS aligned with Result&lt;T&gt; — handlers never throw, behaviors compose cleanly.</p>
    <span class="eco-tag">nuget</span>
  </div>
</a>

<a class="eco-card" href="/MonadicSharp/leaf/">
  <div class="eco-card-header" style="background:#16a34a">Leaf</div>
  <div class="eco-card-body">
    <strong>MonadicLeaf</strong>
    <p>Roslyn analyzers that enforce green-code rules. Green Score 0–100 per project. Auto-migration for common violations.</p>
    <span class="eco-tag wip">wip</span>
  </div>
</a>

<a class="eco-card" href="/MonadicSharp/opencode/">
  <div class="eco-card-header" style="background:#0369a1">OpenCode</div>
  <div class="eco-card-body">
    <strong>MonadicSharp × OpenCode</strong>
    <p>Green-code analysis and auto-migration inside your OpenCode AI coding session. /forge-analyze, /green-check, /migrate.</p>
    <span class="eco-tag">tooling</span>
  </div>
</a>

<a class="eco-card" href="/MonadicSharp/agentscope/">
  <div class="eco-card-header" style="background:#ea580c">AgentScope</div>
  <div class="eco-card-body">
    <strong>AgentScope</strong>
    <p>AI agent observability platform. Pipeline tracing, metrics dashboard, circuit breakers, alerts — native .NET.</p>
    <span class="eco-tag wip">wip</span>
  </div>
</a>

</div>

→ [Ecosystem](/ecosystem/) · [Templates](/templates) · [Try it ▶](/try-it)

</div>
