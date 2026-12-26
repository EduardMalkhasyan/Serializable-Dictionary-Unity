<h1 align="center">Serializable Dictionary</h1>

<p align="center">Edit keys and values in the Unity Inspector. Read them from C# like a regular dictionary.</p>

<p align="center">
  <strong>Unity 2022.3+</strong> &nbsp;·&nbsp; Odin optional &nbsp;·&nbsp; <a href="LICENSE">MIT</a> &nbsp;·&nbsp; v1.0.0
</p>

<p align="center">
  <a href="#install"><strong>Install</strong></a> &nbsp; · &nbsp; <a href="#first-dictionary">First dictionary</a> &nbsp; · &nbsp; <a href="#use-it-in-your-script">Code</a> &nbsp; · &nbsp; <a href="Documentation~/Migration.md">Upgrade</a> &nbsp; · &nbsp; <a href="https://github.com/EduardMalkhasyan/Serializable-Dictionary-Unity/releases/download/v1.0.0/com.serializabledictionary.unity-1.0.0.tgz">Download .tgz</a>
</p>

<p align="center">
  <a href="Documentation~/Images/First-Dictionary.png"><img src="Documentation~/Images/First-Dictionary.png" width="600" alt="Expanded Fruit field in Unity with Apples set to 3, Pears set to 2 and the add and remove buttons below the rows"></a>
</p>

<p align="center">Two rows in the Inspector. <strong>5 pieces of fruit</strong> in Play Mode.</p>

## Install

Open **Window → Package Management → Package Manager** in Unity 6. In Unity 2022, open **Window → Package Manager**. Choose **+ → Install package from Git URL** (or **Add package from git URL**), paste the line below and confirm.

```text
https://github.com/EduardMalkhasyan/Serializable-Dictionary-Unity.git#v1.0.0
```

**Prefer a file?** [Download the package](https://github.com/EduardMalkhasyan/Serializable-Dictionary-Unity/releases/download/v1.0.0/com.serializabledictionary.unity-1.0.0.tgz), keep it compressed and choose **+ → Install package from tarball**. Pick one install method.

> [!NOTE]
> Already using a dictionary package or loose scripts? [Check the migration guide](Documentation~/Migration.md) first. Keep a single copy of the code to avoid duplicate classes.

## First dictionary

1. In Package Manager, select **Serializable Dictionary → Samples → First Dictionary → Import**.
2. Choose **GameObject → Create Empty**. In the Inspector, click **Add Component** and search for **First Dictionary**.
3. Expand **Fruit**. The left column holds keys, such as `Apples`. The right column holds their values. Press **Play** and open **Window → General → Console**.

```text
Apples: 3, Pears: 2, Total: 5
```

### Edit the list

Stop Play Mode. Set **Apples** to **6**. Click **+** at the bottom right, type **Plums** in the new key field and enter **4** in the value field. Press Play again. The new total is **12**.

<p align="center">
  <a href="Documentation~/Images/Three-Fruits.png"><img src="Documentation~/Images/Three-Fruits.png" width="600" alt="First Dictionary after editing the rows to Apples 6, Pears 2 and Plums 4"></a>
</p>

Drag the handle on the left to reorder rows. To remove a row, select it and click **−**. These captures use Unity’s built-in Inspector. Odin can style the controls differently.

<details>
<summary><strong>Seeing a duplicate key warning?</strong></summary>

<p align="center">
  <a href="Documentation~/Images/Duplicate-Key.png"><img src="Documentation~/Images/Duplicate-Key.png" width="600" alt="A second Apples row triggers the warning Duplicate key. The first row wins."></a>
</p>

Here, `fruit["Apples"]` returns **3**. The second Apples row is still editable. Give it a unique key, or select it and click **−**. An unassigned object key is skipped until you assign it.

</details>

## Use it in your script

Create `Inventory.cs` under `Assets`, paste this example and attach **Inventory** to a GameObject. The starting count is 3. Change it in the Inspector and press Play.

```csharp
using Project.Tools.DictionaryHelp;
using UnityEngine;

public sealed class Inventory : MonoBehaviour
{
    [SerializeField] private SerializableDictionary<string, int> items = new()
    {
        { "Potion", 3 }
    };

    private void Start()
    {
        if (items.TryGetValue("Potion", out int count))
        {
            Debug.Log($"Potions in bag: {count}");
        }
    }
}
```

| Task | C# |
| --- | --- |
| Add or replace a value | `items["Potion"] = 5;` |
| Read a key that might be missing | `items.TryGetValue("Potion", out int count);` |
| Remove a key | `items.Remove("Potion");` |
| Count unique keys | `items.Count` |

A serialized field stores what you author in a scene, asset or prefab. For changes that must survive quitting the game, use a save system such as [Savable ScriptableObjects](https://github.com/EduardMalkhasyan/Savable-ScriptableObjects-Unity).

## More examples

| Import under **Samples** | What it demonstrates | Install first |
| --- | --- | --- |
| [First Dictionary](Samples~/FirstDictionary) | Edit a small inventory and read the total | Nothing extra |
| [UI and Interfaces](Samples~/UIAndInterfaces) | Open `DemoScene` for colors, arrays and interface references | Unity UI |
| [Addressables Wrapper](Samples~/AddressablesWrapper) | Use the optional `AssetReferenceWrapper<T>` helper | Addressables |

<details>
<summary><strong>Assign a component through an interface</strong></summary>

Use the `Project.Tools.InterfaceHelp` namespace. For an existing `IDamageable` interface, declare the field below. Drag a MonoBehaviour that implements the interface onto the field. Read the implementation through `target.Value`.

```csharp
[SerializeField] private InterfaceHolder<IDamageable> target = new(null);
```

The UI and Interfaces sample includes a working implementation.

</details>

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| Duplicate key warning | The first row wins. Rename or remove later rows. Unassigned object keys are skipped until you assign them. |
| Missing key error | Check spelling and capitalization. Use `TryGetValue` for optional keys. The editor indexer logs an error and returns the default. A player build throws for a missing key. |
| The field is invisible | Add `[SerializeField]` and use types Unity can serialize. Wrap nested containers in a serializable class. |
| Namespace missing | Use `Project.Tools.DictionaryHelp`. For custom assembly definitions add a reference to `SerializableDictionary`. |
| Odin is installed | Keep the same field declaration. The package has no Sirenix dependency. Odin can change the appearance of Inspector fields. |

[Migration guide](Documentation~/Migration.md) · [Edit Mode tests](Tests/Editor) · [Unity install guide](https://docs.unity3d.com/6000.3/Documentation/Manual/upm-ui-giturl.html) · [MIT license](LICENSE)
