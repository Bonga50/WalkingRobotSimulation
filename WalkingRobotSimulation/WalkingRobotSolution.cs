namespace WalkingRobotSimulation
{
    internal class WalkingRobotSolution
    {
        public int RobotSim(int[] commands, int[][] obstacles)
        {
            int x = 0, y = 0;
            int xUnitsMoved = 0, yUnitsMoved = 0;
            char direction = 'N';
            int maxDist = 0;
            Dictionary<int, List<int>> xobstacleMap = new Dictionary<int, List<int>>();
            Dictionary<int, List<int>> yobstacleMap = new Dictionary<int, List<int>>();
            for (int i = 0; i < obstacles.Length; i++)
            {
                
                if (!xobstacleMap.ContainsKey(obstacles[i][0]))
                {
                    xobstacleMap.Add(obstacles[i][0], new List<int> { obstacles[i][1] });
                }
                else
                {
                    xobstacleMap[obstacles[i][0]].Add(obstacles[i][1]);
                }

                if (!yobstacleMap.ContainsKey(obstacles[i][1]))
                {
                    yobstacleMap.Add(obstacles[i][1], new List<int> { obstacles[i][0] });
                }
                else
                {
                    yobstacleMap[obstacles[i][1]].Add(obstacles[i][0]);
                }
            }



            for (int i = 0; i < commands.Length; i++)
            {
                if (commands[i] < 0)
                {
                    direction = DirectionChange(direction, commands[i]);
                }
                else
                {
                    (int, int) originalPosition = (x, y);

                    switch (direction)
                    {
                        case 'N':
                            List<int> tempObs = xobstacleMap.ContainsKey(x) ? xobstacleMap[x] : new List<int>();
                            if (tempObs.Count > 0)
                            {
                                int maxY = y + commands[i];
                                foreach (int obsY in tempObs)
                                {
                                    if (obsY > y && obsY <= maxY)
                                    {
                                        maxY = obsY - 1;
                                    }
                                }
                                y = maxY;
                            }
                            else
                            {
                                y = y + commands[i];
                            }
                            ;
                            break;
                        case 'W':
                            List<int> tempObs2 = yobstacleMap.ContainsKey(y) ? yobstacleMap[y] : new List<int>();
                            if (tempObs2.Count > 0)
                            {
                                int minX = x - commands[i];
                                foreach (int obsX in tempObs2)
                                {
                                    if (obsX < x && obsX >= minX)
                                    {
                                        minX = obsX + 1;
                                    }
                                }
                                x = minX;
                            }
                            else
                            {
                                x = x - commands[i];
                            }
                            ; break;
                        case 'S':
                            List<int> tempObs3 = xobstacleMap.ContainsKey(x) ? xobstacleMap[x] : new List<int>();
                            if (tempObs3.Count > 0)
                            {
                                int minY = y - commands[i];
                                foreach (int obsY in tempObs3)
                                {
                                    if (obsY < y && obsY >= minY)
                                    {
                                        minY = obsY + 1;
                                    }
                                }
                                y = minY;
                            }
                            else
                            {
                                y = y - commands[i];
                            }
                            ; break;
                        case 'E':
                            List<int> tempObs4 = yobstacleMap.ContainsKey(y) ? yobstacleMap[y] : new List<int>();
                            if (tempObs4.Count > 0)
                            {
                                int maxX = x + commands[i];
                                foreach (int obsX in tempObs4)
                                {
                                    if (obsX > x && obsX <= maxX)
                                    {
                                        maxX = obsX - 1;
                                    }
                                }
                                x = maxX;
                            }
                            else
                            {
                                x = x + commands[i];
                            }
                            ; break;
                    }

                   

                    xUnitsMoved = x;
                    yUnitsMoved = y;
                    int tempMaxDist = xUnitsMoved * xUnitsMoved + yUnitsMoved * yUnitsMoved;
                    maxDist = Math.Max(maxDist, tempMaxDist);

                }
            }

            return maxDist;

        }

        public char DirectionChange(char currentDirection, int turnCommand)
        {
            if (turnCommand == -2)
            {
                switch (currentDirection)
                {
                    case 'N': return 'W';
                    case 'W': return 'S';
                    case 'S': return 'E';
                    case 'E': return 'N';
                }
            }
            else if (turnCommand == -1)
            {
                switch (currentDirection)
                {
                    case 'N': return 'E';
                    case 'E': return 'S';
                    case 'S': return 'W';
                    case 'W': return 'N';
                }
            }

            return currentDirection;
        }


    }
}
