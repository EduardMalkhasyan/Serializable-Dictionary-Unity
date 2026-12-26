# Moving an existing project to Serializable Dictionary

Back up your project, including its metadata. Keep your own components, scenes and assets. Remove duplicate framework scripts and install the [package](../README.md#install) once.

## Package Manager

If the existing dependency has a different ID, replace its entry in `Packages/manifest.json` with the one below. Update the ID in `testables` if you use the package tests. For an embedded package, replace its directory instead.

```json
"com.serializabledictionary.unity": "https://github.com/EduardMalkhasyan/Serializable-Dictionary-Unity.git#v1.0.0"
```

If you imported the sample scripts already, keep those copies or back up any edits and replace them. Importing two versions can introduce conflicting types or asset GUIDs.

## Code references

Reference `SerializableDictionary` from a custom assembly definition that uses the runtime types. Scripts outside an assembly definition get the reference automatically.

| Type | Namespace |
| --- | --- |
| SerializableDictionary | Project.Tools.DictionaryHelp |
| InterfaceHolder | Project.Tools.InterfaceHelp |
| UnityObjectWrapper | Project.Tools.Help |

The dictionary stores its rows in `dictionaryList`. Each row contains `Key`, `Value`, `index` and `isKeyDuplicated`. Rows retain their order. When multiple rows contain the same key, the first row supplies the live value. Later rows keep their own values so you can correct their keys. Removing a live key removes all rows for that key on the next serialization. A row with an unassigned key stays available for editing and does not supply a live entry.

Use `TryGetValue` when a key might be missing. The existing indexer logs an error and returns the default value for a missing key in the Editor. Player builds follow the base dictionary and throw `KeyNotFoundException`. The indexer now supports assignment.

The two property drawers are in the editor-only assembly `SerializableDictionary.Editor`. If an editor script references a drawer directly, add that reference too. Code using reflection or saved assembly-qualified type names should account for the assembly change.

If you used the old optional Addressables archive, install Addressables and import **Addressables Wrapper** from Samples. Remove the old helper and update references to `UnityObjectWrapper` as shown above. The sample keeps `ProjectTools.AssetReferenceWrapper<T>`.

After importing, inspect a populated dictionary, check any duplicate warnings, change a value, save and reopen the scene or asset. Verify any custom serializers against a copy of your saved data before shipping.
