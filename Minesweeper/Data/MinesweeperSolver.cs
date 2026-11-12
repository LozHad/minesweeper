using System;
using System.Collections.Generic;
using System.Linq;

namespace Minesweeper.Data
{
    public static class MinesweeperSolver
    {
        private class Constraint
        {
            public HashSet<int> Cells { get; }
            public int Mines { get; }

            public Constraint(HashSet<int> cells, int mines)
            {
                Cells = cells;
                Mines = mines;
            }
        }

        public static bool IsSolvable(
            bool[,] mines,
            int width,
            int height,
            int mineCount,
            int firstX,
            int firstY)
        {
            bool[,] opened = new bool[width, height];
            HashSet<int> knownMines = new();

            Reveal(firstX, firstY);

            while (true)
            {
                if (AllSafeCellsOpened())
                    return true;

                List<Constraint> constraints = BuildConstraints();

                HashSet<int> safeCells = new();
                HashSet<int> newMines = new();

                // Простые правила и сравнение ограничений.
                for (int i = 0; i < constraints.Count; i++)
                {
                    Constraint current = constraints[i];

                    if (current.Mines < 0 ||
                        current.Mines > current.Cells.Count)
                        return false;

                    if (current.Mines == 0)
                    {
                        safeCells.UnionWith(current.Cells);
                    }
                    else if (current.Mines == current.Cells.Count)
                    {
                        newMines.UnionWith(current.Cells);
                    }

                    for (int j = 0; j < constraints.Count; j++)
                    {
                        if (i == j)
                            continue;

                        Constraint other = constraints[j];

                        // Проверяем, является ли current подмножеством other.
                        if (!current.Cells.IsSubsetOf(other.Cells))
                            continue;

                        HashSet<int> difference =
                            new HashSet<int>(other.Cells);

                        difference.ExceptWith(current.Cells);

                        int differenceMines =
                            other.Mines - current.Mines;

                        if (differenceMines < 0 ||
                            differenceMines > difference.Count)
                            return false;

                        if (difference.Count == 0)
                            continue;

                        if (differenceMines == 0)
                        {
                            safeCells.UnionWith(difference);
                        }
                        else if (differenceMines == difference.Count)
                        {
                            newMines.UnionWith(difference);
                        }
                    }
                }

                // Проверяем, не противоречат ли выводы друг другу.
                if (safeCells.Overlaps(newMines))
                    return false;

                bool changed = false;

                foreach (int cell in newMines)
                {
                    if (knownMines.Add(cell))
                        changed = true;
                }

                foreach (int cell in safeCells)
                {
                    int x = cell % width;
                    int y = cell / width;

                    if (mines[x, y])
                        return false;

                    if (!opened[x, y])
                    {
                        Reveal(x, y);
                        changed = true;
                    }
                }

                if (!changed)
                    return false;
            }

            List<Constraint> BuildConstraints()
            {
                List<Constraint> result = new();
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (!opened[x, y])
                            continue;

                        HashSet<int> cells = new();
                        int knownAdjacentMines = 0;

                        for (int dy = -1; dy <= 1; dy++)
                        {
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                if (dx == 0 && dy == 0)
                                    continue;

                                int nx = x + dx;
                                int ny = y + dy;

                                if (!Inside(nx, ny))
                                    continue;

                                int id = ny * width + nx;

                                if (knownMines.Contains(id))
                                {
                                    knownAdjacentMines++;
                                }
                                else if (!opened[nx, ny])
                                {
                                    cells.Add(id);
                                }
                            }
                        }

                        if (cells.Count == 0)
                            continue;

                        int remaining =
                            CountAdjacentMines(x, y) - knownAdjacentMines;

                        result.Add(new Constraint(cells, remaining));
                    }
                }

                // Общее количество оставшихся мин на поле.
                HashSet<int> allUnknown = new();

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int id = y * width + x;

                        if (!opened[x, y] && !knownMines.Contains(id))
                            allUnknown.Add(id);
                    }
                }

                int remainingMines = mineCount - knownMines.Count;

                if (allUnknown.Count > 0)
                {
                    result.Add(
                        new Constraint(allUnknown, remainingMines));
                }

                return result;
            }

            void Reveal(int startX, int startY)
            {
                Queue<(int x, int y)> queue = new();
                queue.Enqueue((startX, startY));

                while (queue.Count > 0)
                {
                    var cell = queue.Dequeue();

                    int x = cell.x;
                    int y = cell.y;

                    if (!Inside(x, y) || opened[x, y])
                        continue;

                    if (mines[x, y])
                        return;

                    opened[x, y] = true;

                    if (CountAdjacentMines(x, y) != 0)
                        continue;

                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx;
                            int ny = y + dy;

                            if (Inside(nx, ny) && !opened[nx, ny])
                                queue.Enqueue((nx, ny));
                        }
                    }
                }
            }

            int CountAdjacentMines(int x, int y)
            {
                int count = 0;

                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0)
                            continue;

                        int nx = x + dx;
                        int ny = y + dy;

                        if (Inside(nx, ny) && mines[nx, ny])
                            count++;
                    }
                }
                return count;
            }

            bool AllSafeCellsOpened()
            {
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (!mines[x, y] && !opened[x, y])
                            return false;
                    }
                }

                return true;
            }

            bool Inside(int x, int y)
            {
                return x >= 0 && x < width &&
                       y >= 0 && y < height;
            }
        }
    }
}