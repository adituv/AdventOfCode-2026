# Advent of Code, Day 3

## Problem

*See the [problem description][aoc3] for the full description*

Given a rectangular grid where each space contains either `#` or `.`, how many squares
formed by four distinct `#` symbols are there?

## Brainstorming

I feel like there's probably a clever algorithm related to octrees, but I am not aware of
one.  The brute force solution would be O(mn) for each possible square starting position,
for an overall complexity of O((mn)^2).  Is it possible to reduce this complexity with
e.g. a recursive algorithm that shrinks the search space?

## Solution Notes

I decided to just solve it with a relatively obvious method, and look up other solutions
later to see the clever algorithms:

* I maintain a collection of all possible squares (initially a `List<Square>`)
* Whenever I encounter a '#' in the input, I add squares of all sizes, with the
  current position as the top left corner of the square.
* Whenever I encounter a '.' in the input, I remove all squares where any corner
  is at the current position

These alone weren't enough, so I swapped the data structure to a `HashSet<Square>`,
and the speed became acceptable.  Unfortunately, Part 2 slowed this down to a crawl
again, taking about 8 minutes to run.

On the second pass, I instead read the input ahead of time and wrapped it in a custom
Grid class with a backing BitArray.  Instead of keeping the set of squares, I now
loop over a predicate `Grid.IsSquare`, counting the number of successes.  This vastly
reduces overhead, likely due to the lack of allocations, and now runs in 4.5 seconds.

[aoc3]: https://adventofcode.com/2026/day/3
[AddOrUpdate]: https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2.addorupdate?view=net-11.0
[GetValueOrDefault]: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault?view=net-11.0
