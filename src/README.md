# Source code (3.0.0)

- `server/`: SPT server mod (C#, .NET 10) and its data in `db/` (quests, Arena rework, texts in 16 languages)
- `client/`: F12 settings plugin (BepInEx, IL2CPP)

This code was recovered from the released 3.0.0 DLLs, so it has few comments and some variable names are generic.

## Build

```
cd src/server
dotnet build -c Release -p:SptDir="C:\path\to\SPT\SPT_Runtime"

cd ../client
dotnet build -c Release -p:GameDir="C:\path\to\SPT"
```

For the client, start the game once with BepInEx first, so that `BepInEx/interop` exists.
Copy the built DLLs and the `db` folder to the locations given in the main README.
