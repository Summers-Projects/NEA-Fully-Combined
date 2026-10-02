using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA_Fully_Combined
{
    internal class Matrix
    {
        private float[,] TwoByTwo;
        public void SetMatrix(float TopLeft, float TopRight, float BottomLeft, float BottomRight)
        {
            TwoByTwo = new float[2, 2];
            TwoByTwo[0, 0] = TopLeft;
            TwoByTwo[0, 1] = TopRight;
            TwoByTwo[1, 0] = BottomLeft;
            TwoByTwo[1, 1] = BottomRight;
        }
        public void UpdateSingleElement(string Pos, float NewFloat)
        {
            if (Pos == "TopLeft")
            {
                TwoByTwo[0, 0] = NewFloat;
            }
            else if (Pos == "TopRight")
            {
                TwoByTwo[0, 1] = NewFloat;
            }
            else if (Pos == "BottomLeft")
            {
                TwoByTwo[1, 0] = NewFloat;
            }
            else if (Pos == "BottomRight")
            {
                TwoByTwo[1, 1] = NewFloat;
            }
        }
        public void UpdateAllElements(string Pos, float NewFloat)
        { // If a position is given it is set to 0
            if (Pos != "")
            {
                UpdateSingleElement(Pos, 0);
            }
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    if (TwoByTwo[i, j] != 0)
                    {
                        TwoByTwo[i, j] = NewFloat;
                    }
                }
            }
        }
        public Tuple<List<string>, float> GetMaxVal()
        {
            float HighestVal = 0;
            List<string> Positions = new List<string>();
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    if (TwoByTwo[i, j] > HighestVal)
                    { // If the float in that position is greater then the highest value found so far
                        Positions.Clear();
                        HighestVal = TwoByTwo[i, j];
                        if (i == 0 & j == 0)
                        {
                            Positions.Add("TopLeft");
                        }
                        if (i == 0 & j == 1)
                        {
                            Positions.Add("TopRight");
                        }
                        if (i == 1 & j == 0)
                        {
                            Positions.Add("BottomLeft");
                        }
                        if (i == 1 & j == 1)
                        {
                            Positions.Add("BottomRight");
                        }
                    }
                    else if (TwoByTwo[i, j] == HighestVal)
                    { // If it is equal then add the position to list
                        if (i == 0 & j == 0)
                        {
                            Positions.Add("TopLeft");
                        }
                        if (i == 0 & j == 1)
                        {
                            Positions.Add("TopRight");
                        }
                        if (i == 1 & j == 0)
                        {
                            Positions.Add("BottomLeft");
                        }
                        if (i == 1 & j == 1)
                        {
                            Positions.Add("BottomRight");
                        }
                    }
                }
            }
            return new Tuple<List<string>, float>(Positions, HighestVal);
        }
        public Tuple<List<string>, float> GetMinVal()
        {
            float LowestVal = 1;
            List<string> Positions = new List<string>();
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    if (TwoByTwo[i, j] < LowestVal)
                    {
                        Positions.Clear();
                        LowestVal = TwoByTwo[i, j];
                        if (i == 0 & j == 0)
                        {
                            Positions.Add("TopLeft");
                        }
                        if (i == 0 & j == 1)
                        {
                            Positions.Add("TopRight");
                        }
                        if (i == 1 & j == 0)
                        {
                            Positions.Add("BottomLeft");
                        }
                        if (i == 1 & j == 1)
                        {
                            Positions.Add("BottomRight");
                        }
                    }
                    else if (TwoByTwo[i, j] == LowestVal)
                    {
                        if (i == 0 & j == 0)
                        {
                            Positions.Add("TopLeft");
                        }
                        if (i == 0 & j == 1)
                        {
                            Positions.Add("TopRight");
                        }
                        if (i == 1 & j == 0)
                        {
                            Positions.Add("BottomLeft");
                        }
                        if (i == 1 & j == 1)
                        {
                            Positions.Add("BottomRight");
                        }
                    }
                }
            }
            return new Tuple<List<string>, float>(Positions, LowestVal);
        }
    }
}
