# sim/

Pure C# simulation core, packaged as a Unity local package so the same code runs in Unity and in `dotnet test`.

Structure (created by task P0-02):
- `package.json` — `com.indietoempire.sim`
- `Runtime/IndieToEmpire.Sim.asmdef` — `noEngineReferences: true`
- `Runtime/` — game logic, namespace `IndieToEmpire.Sim`
- `Tests~/` — NUnit test project; Unity ignores folders ending in `~`

Run tests: `tools/test-sim.sh`
