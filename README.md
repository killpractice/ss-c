1. I have moved the method inside Solution.cs but I left it here for posterity
2. The run can be easily performed using version one, but I have also added some test helpers/wrappers inside TestSolution.cs
3. I have added also some unit tests within the solution that helped me while working on the implementation

****For the solution within the current folder****

```
Console.WriteLine(Encode("abcd"));


string Encode(string value)
    {
      var charArr = value.ToCharArray();
      var valueLength = charArr.Length;

      if (valueLength == 0)
      {
        return string.Empty;
      }

      if (valueLength == 1)
      {
        return value + 1;
      }

      var result = new StringBuilder();

      for (int charIterator = 0; charIterator <= valueLength - 1;)
      {

        int currentMaxOccurence = 1;
        int duplicateCounter = charIterator + 1;

        while (duplicateCounter < valueLength && charArr[charIterator] == charArr[duplicateCounter])
        {
          currentMaxOccurence++;
          duplicateCounter++;
        }

        result.Append(charArr[charIterator]);
        result.Append(currentMaxOccurence);
        
        charIterator += currentMaxOccurence;
      }

      return result.ToString();
    }
```