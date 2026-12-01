# Advent of Code, Day 1

## Problem

*See the [problem description][aoc1] for the full description*

* Part 1: find the three most common numbers in the input list, and take their product
* Part 2: find the three least common numbers in the input list, and take their product

## Solution Notes

I vaguely remembered that this should be possible in O(n) time and O(1) space, but not
the algorithm for that.  Instead, I decided to not be fancy and to just use a naive solution,
and build a map between input number and frequency.

I haven't used C# regularly in a long time, so I wanted to brush up on some of the language
features.  Unfortunately, there is no equivalent to `Take()` in query statements, so I wasn't
able to use these sensibly.

My first pass used [`ConcurrentDictionary.AddOrUpdate`][AddOrUpdate].  This was the main part that
slowed me down as I was looking for an equivalent method on the built-in Dictionary class, and
other Dictionaries like SortedDictionary.  I'm surprised none exists, though I suppose that
the updated solution using [`GetValueOrDefault`][GetValueOrDefault] is natural enough in this case.
I'd still like an `AddOrUpdate` method or equivalent for when the default value in this context is not 0.

[aoc1]: https://adventofcode.com/2026/day/1
[AddOrUpdate]: https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2.addorupdate?view=net-11.0
[GetValueOrDefault]: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault?view=net-11.0
