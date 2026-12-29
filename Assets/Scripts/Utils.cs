using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Utils
{
    public static int[] ShuffleNumbersArray (int[] numbers)
    {
        int[] shuffledArray = numbers.Clone() as int[];

        for (int i = 0; i < shuffledArray.Length; i++)
        {
            int temp = shuffledArray[i];
            int r = Random.Range(i, shuffledArray.Length);
            shuffledArray[i] = shuffledArray[r];
            shuffledArray[r] = temp;
        }

        return shuffledArray;
    }

    public static T[] ShuffleArray<T> (T[] array)
    {
        List<T> shuffledArray = new List<T>(array);

        for (int i = 0; i < array.Length; i++)
        {
            T temp = shuffledArray[i];
            int r = Random.Range(i, array.Length);
            shuffledArray[i] = shuffledArray[r];
            shuffledArray[r] = temp;
        }

        return shuffledArray.ToArray();
    }

    public static int GetRandomSign ()
    {
        // Return -1 or 1
        return UnityEngine.Random.Range(0, 2) * 2 - 1;
    }

    public static T[] RepeatArrayElementsBy<T> (T[] array, int repeatCount)
    {
        List<T> repeatedArray = new List<T>(array);

        // repeatCount = 1 means each item is repeated once
        for (int i = 0; i < repeatCount; i++)
        {
            repeatedArray.AddRange(array);
        }

        return repeatedArray.ToArray();
    }
}