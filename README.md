# NUnit .NET 9.0 Pluggable Agent

## Building

```
build -t Test
build -t Package
```

`build` wraps the [NUnit.Cake.Recipe](https://github.com/nunit/NUnit.Cake.Recipe) Cake script.
The GitHub Actions workflows follow the standard templates kept with the recipe, in
[NUnit.Cake.Recipe/templates/github-actions](https://github.com/nunit/NUnit.Cake.Recipe/tree/main/templates/github-actions).
