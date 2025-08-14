using System;
using System.Reflection;

namespace Shasta
{
    public class ShastaLibrary
    {
        public bool Check(string str)
        {
            // Use reflection to create instances from the referenced assemblies
            var denaliType = Assembly.Load("AWS.Horizon.Denali").GetType("AWS.Horizon.Denali.DenaliLibrary");
            var olympusType = Assembly.Load("AWS.Horizon.Olympus").GetType("AWS.Horizon.Olympus.OlympusLibrary");

            dynamic denali = Activator.CreateInstance(denaliType);
            dynamic olympus = Activator.CreateInstance(olympusType);

            return denali.Check(str) || olympus.Check(str) || str == "shasta";
        }
    }
}