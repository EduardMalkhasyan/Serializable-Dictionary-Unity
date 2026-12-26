# Optional Addressables wrapper

Install **Addressables** (`com.unity.addressables`) before importing this sample. The helper preserves the old `ProjectTools.AssetReferenceWrapper<T>` name and stores an `AssetReference`. A component can use the field below with `using ProjectTools;`, `using UnityEngine;` and `using UnityEngine.AddressableAssets;`.

```csharp
[SerializeField] private AssetReferenceWrapper<AssetReference> icon;
```

Assign an addressable asset in the Inspector. Read `icon.Value` to get the reference. Loading and releasing the asset remain the responsibility of your code.

Remove the previous Addressables helper before importing this sample. The old archive replaced `Wrappers.cs`. The package supplies `UnityObjectWrapper<T>` under `Project.Tools.Help` and keeps the optional Addressables type in its own file.
