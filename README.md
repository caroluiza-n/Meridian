# Meridian

> Your AI-powered guide to tonight's sky.

Meridian tells you what you can see in the night sky from where you are: planets, the Moon's phase, the International Space Station passing overhead, meteor showers, and explains it all in plain language with the help of AI.

*In astronomy, the **meridian** is the imaginary line that runs across the sky from north to south, passing straight overhead. A star or planet is at its best for observing when it crosses it.*

## Status

🚧 Early development.

## Tech stack

- .NET 10
- Blazor Web App (Interactive Server)
- xUnit

## Project structure

```
src/
  Meridian.Web/          Blazor web app (UI)
  Meridian.Core/         Astronomy calculations (coordinates, positions, Moon phase...)
tests/
  Meridian.Core.Tests/   Unit tests for the astronomy calculations
```

## Running locally

```bash
dotnet run --project src/Meridian.Web
```

## Running the tests

```bash
dotnet test
```

## Credits

- Moon photo: "Moon LROC WAC Nearside Mosaic", NASA/Goddard Space Flight Center/Arizona State University (Lunar Reconnaissance Orbiter), public domain, via the [USGS](https://www.usgs.gov/). Resized for the web.
- Astronomical algorithms: Jean Meeus, *Astronomical Algorithms*, 2nd ed.; ΔT polynomials by Espenak and Meeus (NASA).
