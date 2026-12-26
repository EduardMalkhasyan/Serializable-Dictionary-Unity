# UI and Interfaces

Install **Unity UI** (`com.unity.ugui`) before importing this sample. Open **DemoScene** and select **Example**.

- Expand **Int To String Dictionary** and **String To Color Dictionary**. Change a color and press Play. The labels and backgrounds use those dictionaries.
- Inspect **String To Int Array Dictionary** for a value that has multiple elements.
- The **Serialized Interface** field and the entry named `interface_1` both refer to the Example component. Its `MyTestInterface` implementation writes to the Console on Play. Choose **Call** from the component menu to invoke the dictionary entry.

This is the original demo. If your project already includes its Example script and scene, keep a single copy to avoid duplicate types and asset identifiers. The demo only displays data. Its original input module is disabled at runtime, so it works without legacy input.
