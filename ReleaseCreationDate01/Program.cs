// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Console.WriteLine("Write in Assembly version of release: ");

var assemblyVersion = Console.ReadLine().Trim(); //"1.0.8837.17961";// 1.0.8824.39109 

var partsAssemlyVersion = assemblyVersion.Split('.');

Console.WriteLine();

//double daysSinceEpoch = (nowUtc.Date - new DateTime(2000, 1, 1)).TotalDays;

var daysNumber = double.Parse(partsAssemlyVersion[2]);
var secondsNumber = 1.32 * double.Parse(partsAssemlyVersion[3]);
var releaseCreationDate =  new DateTime(2000, 1, 1).AddDays(daysNumber).AddSeconds(secondsNumber);

Console.WriteLine("In UTC: \t" + releaseCreationDate.ToUniversalTime().ToString("dd - MMMM - yyyy  HH:mm:ss"));
Console.WriteLine("\nIn local time:\t" + releaseCreationDate.ToLocalTime().ToString("dd - MMMM - yyyy  HH:mm:ss"));
