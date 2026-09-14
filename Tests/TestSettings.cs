using System.Threading;
using NUnit.Framework;

[assembly: Apartment(ApartmentState.STA)]
[assembly: LevelOfParallelism(1)]
[assembly: NonParallelizable]
[assembly: SetCulture("en-US")]
[assembly: SetUICulture("en-US")]
