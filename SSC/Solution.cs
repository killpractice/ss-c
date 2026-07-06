using System.Text;

namespace SSC
{
  public static class Solution
  {
    public static string Encode(string value)
    {
      var charArr = value.ToCharArray();
      var charArrLength = charArr.Length;

      if (charArrLength == 0)
      {
        return string.Empty;
      }

      if (charArrLength == 1)
      {
        return string.Format("{0}{1}", value, 1);
      }

      var result = new StringBuilder();

      for (int charIterator = 0; charIterator < charArrLength;)
      {

        int currentMaxOccurence = 1;
        int duplicateCounter = charIterator + 1;

        while (duplicateCounter < charArrLength && charArr[charIterator] == charArr[duplicateCounter])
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
  }
}