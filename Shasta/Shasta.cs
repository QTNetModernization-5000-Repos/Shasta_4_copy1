using System;
using Denali;
using Olympus;

namespace Shasta
{
    public class ShastaLibrary
    {
        public bool Check(string str)
        {
            DenaliLibrary denali = new DenaliLibrary();
            OlympusLibrary olympus = new OlympusLibrary();
            return denali.Check(str) || olympus.Check(str) || str == "shasta";
        }
    }
}