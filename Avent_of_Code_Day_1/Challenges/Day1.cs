using System.Text.RegularExpressions;
using Advent_of_Code.Dto;
using Advent_of_Code.Helpers;

namespace Advent_of_Code.Challenges;

internal class Day1 : FileHelper
{
    private readonly int[] _locationIdGroup1;
    private readonly int[] _locationIdGroup2;


    public Day1()
    {
        _locationIdGroup1 = [];
        _locationIdGroup2 = [];
        var result = GetInputData<Location>("input#day1");

       foreach (var t in result)
       {
           _locationIdGroup1 = _locationIdGroup1.Append(t.Group1LocationId).ToArray();
           _locationIdGroup2 = _locationIdGroup2.Append(t.Group2LocationId).ToArray();
       }

    }


    

    public void PartOneCalculateTheDistanceBetweenTwoGroups()
    {
        int[] distance = [];
        // Sort by ascending order
        var sortedLocationIdGroup1 = _locationIdGroup1.OrderBy(x => x).ToArray();
        var sortedLocationIdGroup2 = _locationIdGroup2.OrderBy(x => x).ToArray();


        for (var i = 0; i < sortedLocationIdGroup1.Length; i++)
        {
            var difference = 0;
            if (sortedLocationIdGroup1[i] >= sortedLocationIdGroup2[i])
                difference = sortedLocationIdGroup1[i] - sortedLocationIdGroup2[i];
            else
                difference = sortedLocationIdGroup2[i] - sortedLocationIdGroup1[i];
            distance = distance.Append(difference).ToArray();
        }

        Console.WriteLine("Part One => Distances between the two groups is: {0}", distance.Sum());
    }


    public void PartTwoCalculateTheSimilarityScoreBetweenTwoGroups()
    {
        int[] similarityScore = [];
        foreach (var locationId in _locationIdGroup1)
        {
            var occurence = _locationIdGroup2.Count(x => x == locationId);
            similarityScore = similarityScore.Append(locationId * occurence).ToArray();
        }

        Console.WriteLine("Part Two => The similarity score is: {0}", similarityScore.Sum());
    }
}