# First Dictionary

1. Open any scene and create an empty GameObject.
2. Choose **Add Component → First Dictionary**. Expand **Fruit** in the Inspector.
3. Press **Play** and check the Console. The starting message is `Apples: 3, Pears: 2, Total: 5`.
4. Stop Play mode. Change Apples to 6. Add a row with key `Plums` and value `4`. Press Play again. The total is now 12.

The sample uses `TryGetValue` to read two names and sums every unique entry. Key names are case-sensitive. Try adding a second Apples row. The first row supplies the value until you give the new row a unique key. Use the component’s **Reset** action to restore the two starting entries.
