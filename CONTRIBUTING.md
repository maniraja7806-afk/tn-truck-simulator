# Contributing to TN Truck Simulator – Roads of Tamil Nadu

Contributions are welcome under the **MIT License**!

## Guidelines
1. Keep all gameplay, map data, audio, and persistence **100% offline**—do not add external APIs, cloud auth, or remote map-tile dependencies.
2. Never commit copyrighted commercial truck models, trademarked logos, or commercial songs. Add all original or properly licensed assets to `ASSET_CREDITS.md`.
3. Keep Unity C# systems modular in their respective `Assets/Scripts/<Module>/` namespaces and use `ScriptableObject` assets for truck/cargo/mission data.
4. Run the simulation test suite (`Tests/SimulationTests.cs`) and Unity script compilation check before submitting pull requests.
